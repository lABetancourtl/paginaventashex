# Carrito de compras: invitados y panel admin — guía para el frontend

Este documento describe los cambios del backend en el carrito de compras que el frontend debe implementar:

1. **Carrito para usuarios no logeados (invitados).** Cambia el flujo actual del carrito.
2. **Fusión del carrito al iniciar sesión.**
3. **Nuevas pantallas del panel admin** para consultar carritos.

---

## 0. Convenciones de la API (aplican a todo)

- **Envoltorio de respuesta.** Todas las respuestas tienen esta forma:
  ```json
  {
    "success": true,
    "statusCode": 200,
    "data": { },
    "error": null
  }
  ```
  En error:
  ```json
  {
    "success": false,
    "statusCode": 400,
    "data": null,
    "error": { "code": "CART_ERROR", "message": "No hay suficiente stock. Stock disponible: 3." }
  }
  ```
  `error.message` viene en español y se puede mostrar tal cual al usuario.
- **Errores de validación** (body inválido, por ejemplo `quantity` fuera de rango): `400` con `error.code = "VALIDATION_ERROR"` y el primer mensaje de validación.
- **JSON en camelCase.**
- **Los enums viajan como texto** (`"User"`, `"Guest"`, `"LastActivity"`...). En query string también se pueden enviar como texto.
- **Autenticación:** header `Authorization: Bearer <jwt>`.
- **Fechas:** ISO 8601 en UTC (sufijo `Z`). Muéstralas en hora de Colombia.
- **Precios:** pesos colombianos. Pueden llegar con decimales (`124900.0000`); formatéalos sin decimales (`$124.900`).

---

## 1. Carrito para invitados

### 1.1 Cómo funciona

- Un usuario **sin sesión** ahora puede tener carrito. El carrito se guarda en el servidor y se identifica con un **token de invitado** (un GUID) que el backend genera.
- El frontend guarda ese token (recomendado: `localStorage`, clave `cartToken`) y lo envía en **cada** petición del carrito con el header:
  ```
  X-Cart-Token: 3f2c9a1e-8b7d-4c61-9e0a-2d5f6b7c8d9e
  ```
- Un usuario **con sesión** usa su JWT como siempre. **No envíes `X-Cart-Token` cuando hay sesión**, salvo en `POST /api/cart/merge`. Si llegan ambos, el backend usa el JWT e ignora el token.
- **Duración:** el carrito de invitado se borra en el servidor después de **30 días sin cambios**. Si el token guardado ya no existe, el backend se comporta como si no hubiera carrito (ver 1.4).

### 1.2 Endpoints del carrito (cliente)

Todos los endpoints funcionan **con JWT o con `X-Cart-Token`**. Ninguno exige sesión, salvo `merge`.

| Método | Ruta | Body | Respuesta `data` |
|---|---|---|---|
| GET | `/api/cart` | — | `CartResponse` |
| POST | `/api/cart/items` | `{ "variantId": number, "quantity": 1-100 }` | `{ "guestToken": string \| null }` ⚠️ **cambió** |
| PUT | `/api/cart/items/{itemId}` | `{ "quantity": 1-100 }` | `true` |
| DELETE | `/api/cart/items/{itemId}` | — | `true` |
| DELETE | `/api/cart` | — | `true` |
| POST | `/api/cart/merge` | — (requiere JWT **y** `X-Cart-Token`) | `CartResponse` |

> `itemId` es el `id` del item del carrito (`items[].id`), **no** el `variantId`.

**`CartResponse`** (no cambió):
```json
{
  "id": 4,
  "total": 124900,
  "items": [
    {
      "id": 23,
      "productId": 7,
      "variantId": 75,
      "productName": "Camiseta Polo Azul Marino",
      "productImageUrl": "https://res.cloudinary.com/.../xzbyix.png",
      "sizeName": null,
      "colorName": "Azul",
      "colorHexCode": "#1E90FF",
      "sku": "NINO-CAM-003",
      "productPrice": 38000,
      "discountPercent": 15,
      "finalPrice": 32300,
      "quantity": 1,
      "subtotal": 32300
    }
  ]
}
```
Si no hay carrito (invitado nuevo, sin token), `GET /api/cart` devuelve un carrito vacío: `{ "id": 0, "items": [], "total": 0 }`.

### 1.3 ⚠️ Cambio incompatible: `POST /api/cart/items`

- **Antes:** `data` era `true`.
- **Ahora:** `data` es `{ "guestToken": string | null }`.
  - **Invitado sin carrito** (sin token, o con un token que ya no existe): el backend crea un carrito nuevo y devuelve `guestToken` con el token **nuevo**. También lo envía en el header de respuesta `X-Cart-Token`, pero **usa el valor del body**: no depende de la configuración de CORS.
  - **Invitado con carrito válido, o usuario con sesión:** `guestToken` es `null`.

**Regla para el frontend:** si `data.guestToken` no es `null`, guárdalo y **reemplaza** el token anterior.

```ts
const res = await api.post('/api/cart/items', { variantId, quantity }, { headers: cartHeaders() });
if (res.data.data?.guestToken) {
  localStorage.setItem('cartToken', res.data.data.guestToken);
}
```

### 1.4 Casos a manejar

| Situación | Qué responde el backend | Qué hace el frontend |
|---|---|---|
| Invitado sin token hace `GET /api/cart` | Carrito vacío | Mostrar carrito vacío |
| Invitado sin token hace `PUT`, `DELETE` del item o `DELETE` del carrito | `400 CART_TOKEN_REQUIRED` | No debería pasar si la UI solo muestra items existentes. Refrescar el carrito |
| Token guardado ya no existe (expiró) | `GET`: carrito vacío. `PUT`/`DELETE`: `CART_ERROR` (400/404) | Borrar el token local y refrescar el carrito. El próximo `POST /items` dará un token nuevo |
| Token con formato inválido | Igual que no enviar token | Borrar el token local |
| Stock insuficiente o variante no disponible | `400 CART_ERROR` con mensaje | Mostrar `error.message` |

### 1.5 Helper sugerido para los headers

```ts
function cartHeaders(): Record<string, string> {
  const jwt = getAccessToken();            // tu función actual
  if (jwt) return { Authorization: `Bearer ${jwt}` };
  const token = localStorage.getItem('cartToken');
  return token ? { 'X-Cart-Token': token } : {};
}
```

Úsalo en **todas** las llamadas de `/api/cart*`, excepto en `merge` (ver 2).

---

## 2. Fusión del carrito al iniciar sesión

Cuando un invitado con carrito inicia sesión, sus productos deben pasar a su cuenta.

**Cuándo llamar:** justo después de **cualquier** autenticación exitosa (login con contraseña, registro u OTP), **solo si** existe `cartToken` en `localStorage`.

```
POST /api/cart/merge
Authorization: Bearer <jwt nuevo>
X-Cart-Token: <cartToken guardado>
```

**Qué hace el backend:**
- Si el usuario no tenía carrito, el carrito del invitado pasa a ser suyo.
- Si ya tenía uno, se suman las cantidades por variante. El tope es el stock disponible o 100; nunca se reduce lo que el usuario ya tenía. Se descartan los productos que ya no están disponibles.
- El carrito del invitado se elimina.
- Si el token no corresponde a ningún carrito, no hace nada y devuelve el carrito actual del usuario.

**Respuesta:** `data` = `CartResponse` del usuario ya fusionado. Úsalo para actualizar el estado del carrito sin otra llamada.

**Después de la llamada**, sea éxito o error, **borra `cartToken`** de `localStorage`.

| Error | Causa |
|---|---|
| `401` | Falta el JWT o es inválido |
| `400 CART_TOKEN_REQUIRED` | No se envió `X-Cart-Token` |

```ts
async function onAuthenticated() {
  const token = localStorage.getItem('cartToken');
  if (token) {
    try {
      const res = await api.post('/api/cart/merge', null, {
        headers: { Authorization: `Bearer ${getAccessToken()}`, 'X-Cart-Token': token },
      });
      setCart(res.data.data);
    } finally {
      localStorage.removeItem('cartToken');
    }
  } else {
    await refreshCart();
  }
}
```

**Al cerrar sesión:** no hay nada que fusionar. El usuario queda como invitado sin token, con carrito vacío. Su carrito de cuenta sigue guardado en el servidor y vuelve al iniciar sesión.

**Sugerencia de UX:** si la cantidad fusionada quedó menor a la suma (por el tope de stock), no hay aviso del backend. Se puede comparar el carrito antes y después si se quiere mostrar un mensaje.

### 2.1 Checkout

**El checkout sigue requiriendo sesión.** `POST /api/orders` no cambió: exige JWT y `direccionId` de una dirección del usuario. El pago como invitado se implementará más adelante, junto con el módulo de pago.

Flujo actual recomendado:
1. El invitado pulsa "Finalizar compra".
2. Se redirige a login o registro.
3. Tras autenticarse, se hace el `merge` (sección 2).
4. Se continúa al checkout.

---

## 3. Panel admin — carritos

Todos requieren **JWT de un usuario con rol Admin**: sin sesión responden `401` y con otro rol `403`. Base: `/api/admin/carts`.

Todos los totales se calculan con el **precio actual** del producto, con descuento aplicado, no con el precio del momento en que se agregó.

Paginación: 24 elementos por página, con esta forma:
```json
{ "items": [ ], "totalItems": 57, "page": 1, "totalPages": 3 }
```

Errores comunes: `400 INVALID_PAGE` (`page` < 1).

### 3.1 Lista de carritos — `GET /api/admin/carts`

Sirve para soporte al cliente (buscar el carrito de alguien) y para recuperar ventas (carritos de usuarios con productos y sin actividad, a quienes se puede contactar por email).

**Query params** (todos opcionales):

| Param | Valores | Default | Descripción |
|---|---|---|---|
| `type` | `All` \| `User` \| `Guest` | `All` | Tipo de dueño |
| `withItems` | `true` \| `false` | `true` | Solo carritos con al menos un producto |
| `inactiveDays` | entero ≥ 0 | — | Solo carritos sin cambios hace al menos N días (`400 INVALID_INACTIVE_DAYS` si es negativo) |
| `search` | texto | — | Email, nombre o apellido del usuario. Excluye los carritos de invitado |
| `sortBy` | `LastActivity` \| `Total` \| `Created` | `LastActivity` | Siempre descendente |
| `page` | entero ≥ 1 | `1` | |

**Cada item:**
```json
{
  "id": 3,
  "type": "User",
  "usuarioId": 2,
  "usuarioEmail": "b@b.com",
  "usuarioNombre": "Anderson Betancourt",
  "itemsCount": 4,
  "units": 5,
  "total": 165500,
  "createdAtUtc": "2026-11-01T17:16:19.418486Z",
  "updatedAtUtc": "2026-11-01T17:16:19.418486Z"
}
```
En carritos de invitado, `type = "Guest"` y `usuarioId`, `usuarioEmail` y `usuarioNombre` vienen en `null`. `usuarioNombre` también puede ser `null` si el usuario no completó su perfil.

**UI sugerida:** tabla con columnas Tipo (badge Usuario/Invitado), Cliente (nombre + email, o "Invitado"), Productos (`itemsCount`), Unidades, Total, Última actividad (relativa: "hace 3 días") y Creado.
- Filtros arriba: selector de tipo, buscador, "inactivos hace más de N días" y orden.
- Clic en la fila → detalle.
- Si el carrito es de usuario, acceso rápido a copiar el email o a abrir el perfil del usuario.

### 3.2 Detalle de un carrito — `GET /api/admin/carts/{id}`

Devuelve los mismos campos de la lista, más `items`. Cada item trae los campos del `CartResponse` del cliente y además:

| Campo | Descripción |
|---|---|
| `currentStock` | Stock actual de la variante |
| `isAvailable` | La variante está activa y el producto es visible en la tienda |
| `exceedsStock` | `quantity > currentStock`: el cliente no podrá comprar esa cantidad |

```json
{
  "id": 4,
  "type": "User",
  "usuarioId": 4,
  "usuarioEmail": "j@j.com",
  "usuarioNombre": "Jenny Castillo",
  "itemsCount": 3,
  "units": 3,
  "total": 124900,
  "createdAtUtc": "2026-11-29T19:03:40.59978Z",
  "updatedAtUtc": "2026-11-29T19:03:40.59978Z",
  "items": [
    {
      "id": 23, "productId": 7, "variantId": 75,
      "productName": "Camiseta Polo Azul Marino",
      "productImageUrl": "https://...",
      "sizeName": null, "colorName": "Azul", "colorHexCode": "#1E90FF",
      "sku": "NINO-CAM-003",
      "productPrice": 38000, "discountPercent": 15, "finalPrice": 32300,
      "quantity": 1, "subtotal": 32300,
      "currentStock": 30, "isAvailable": true, "exceedsStock": false
    }
  ]
}
```
Errores: `404 CART_NOT_FOUND`.

**UI sugerida:**
- Cabecera con los datos del cliente y las fechas.
- Tabla de items con imagen, producto, talla/color, SKU, precio (tachado si hay descuento), cantidad, subtotal y stock.
- Badges de alerta: "No disponible" (`!isAvailable`) y "Supera el stock" (`exceedsStock`).
- Total al pie.
- Es solo lectura: el admin no modifica carritos.

### 3.3 Métricas — `GET /api/admin/carts/summary?abandonedDays=7`

`abandonedDays` es opcional (default `7`, rango 1–90; fuera de rango responde `400 INVALID_ABANDONED_DAYS`). Solo cuenta carritos con productos.

```json
{
  "activeCarts": 3,
  "userCarts": 3,
  "guestCarts": 0,
  "totalUnits": 12,
  "totalValue": 404200,
  "averageValue": 134733,
  "userCartsValue": 404200,
  "userCartsAverageValue": 134733,
  "guestCartsValue": 0,
  "guestCartsAverageValue": 0,
  "abandonedDays": 7,
  "abandonedCarts": 2,
  "abandonedValue": 279300
}
```

**UI sugerida** (tarjetas en el dashboard o en la página de carritos):
- **Carritos activos**, con el desglose usuarios / invitados (dona o barra).
- **Valor en carritos** (`totalValue`): dinero potencial aún sin comprar.
- **Ticket promedio** (`averageValue`), con el desglose usuarios / invitados.
- **Abandonados**: `abandonedCarts` y `abandonedValue`, con un selector de días (7 / 15 / 30). Al hacer clic, abrir la lista filtrada con `withItems=true&inactiveDays={abandonedDays}`.

> Nota: un carrito se vacía cuando el cliente crea su pedido, así que todo lo que aparece aquí es demanda **aún no comprada**.

### 3.4 Demanda vs. stock — `GET /api/admin/carts/demand`

Variantes que están en carritos, de más a menos unidades, frente a su stock. Sirve para anticipar quiebres de stock y decidir reposición.

**Query params** (opcionales):

| Param | Valores | Default | Descripción |
|---|---|---|---|
| `search` | texto | — | Nombre del producto o SKU |
| `onlyShortage` | `true` \| `false` | `false` | Solo variantes con más unidades en carritos que stock |
| `page` | entero ≥ 1 | `1` | |

**Cada item:**
```json
{
  "variantId": 5,
  "productId": 5,
  "productName": "Camiseta Básica Gris",
  "productImageUrl": "https://...",
  "sizeName": null,
  "colorName": null,
  "sku": "NINO-CAM-001",
  "isActive": true,
  "cartsCount": 2,
  "unitsInCarts": 4,
  "currentStock": 50,
  "shortage": 0
}
```
- `cartsCount`: cuántos carritos tienen la variante.
- `shortage` = `max(0, unitsInCarts - currentStock)`: unidades que el stock no alcanzaría a cubrir.

**UI sugerida:** tabla con imagen, producto, talla/color, SKU, "En carritos" (unidades y número de carritos), stock actual y faltante.
- Resaltar en rojo las filas con `shortage > 0` y en ámbar las que tienen `currentStock` cercano a `unitsInCarts`.
- Badge "Inactiva" si `!isActive`.
- Toggle "Solo con faltante" (`onlyShortage`).
- Desde cada fila, enlace al inventario de la variante para registrar un ajuste de stock: el módulo de inventario existente usa `POST /api/inventory/movements` y `POST /api/inventory/adjustments`.

### 3.5 Navegación sugerida en el admin

- Menú **"Carritos"** con dos pestañas: **Carritos** (lista + detalle) y **Demanda vs. stock**.
- Las tarjetas de **métricas** arriba de la pestaña Carritos y/o en el dashboard principal.

---

## 4. Checklist para el frontend

**Tienda (cliente)**
- [ ] Helper `cartHeaders()`: JWT si hay sesión; si no, `X-Cart-Token` si existe.
- [ ] Usarlo en todas las llamadas a `/api/cart*`.
- [ ] Permitir agregar al carrito sin sesión (quitar cualquier redirección a login en "Agregar al carrito").
- [ ] `POST /api/cart/items`: leer `data.guestToken` y, si viene, guardarlo o reemplazarlo en `localStorage`. Ajustar el código que esperaba `data === true`.
- [ ] Mostrar el carrito (`GET /api/cart`) también para invitados, incluido el contador del header.
- [ ] Manejar `CART_TOKEN_REQUIRED` y los token expirados (borrar el token y refrescar).
- [ ] Tras login, registro y OTP: llamar a `POST /api/cart/merge` si hay `cartToken`, actualizar el carrito con la respuesta y borrar el token.
- [ ] Checkout: si es invitado, redirigir a login o registro y volver al checkout después del merge.

**Admin**
- [ ] Página de lista de carritos con filtros, orden y paginación (3.1).
- [ ] Página de detalle de un carrito con las alertas de stock y disponibilidad (3.2).
- [ ] Tarjetas de métricas con el selector de días de abandono (3.3).
- [ ] Tabla de demanda vs. stock con el filtro de faltante (3.4).
- [ ] Rutas protegidas solo para el rol Admin.

---

## 5. Pendiente del backend (no implementar aún)

- **Checkout y pago como invitado:** `POST /api/orders` sin sesión, con datos de contacto y dirección en el body. Se definirá con el módulo de pago.
- **CORS:** si el frontend corre en otro origen, el backend deberá exponer el header `X-Cart-Token`. Por eso se recomienda leer el token del **body** (`data.guestToken`).
