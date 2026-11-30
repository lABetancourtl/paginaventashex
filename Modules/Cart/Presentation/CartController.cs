using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaginaVentasNet.Api.Common.Responses;
using PaginaVentasNet.Api.Controllers;
using PaginaVentasNet.Api.Modules.Cart.Application;
using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.UseCases;

namespace PaginaVentasNet.Api.Modules.Cart.Presentation;

/// <summary>
/// Controller para la gestión del carrito de compras.
/// Funciona para usuarios autenticados (JWT) y para invitados (header X-Cart-Token).
/// Si llegan ambos, se usa el usuario autenticado.
/// Sin [Authorize] en la clase: los endpoints son públicos salvo los que lo declaran (merge).
/// </summary>
[Route("api/cart")]
public class CartController : ApiController
{
    public const string CartTokenHeader = "X-Cart-Token";

    private readonly GetCartUseCase _getCartUseCase;
    private readonly AddCartItemUseCase _addCartItemUseCase;
    private readonly UpdateCartItemUseCase _updateCartItemUseCase;
    private readonly RemoveCartItemUseCase _removeCartItemUseCase;
    private readonly ClearCartUseCase _clearCartUseCase;
    private readonly MergeGuestCartUseCase _mergeGuestCartUseCase;

    public CartController(
        GetCartUseCase getCartUseCase,
        AddCartItemUseCase addCartItemUseCase,
        UpdateCartItemUseCase updateCartItemUseCase,
        RemoveCartItemUseCase removeCartItemUseCase,
        ClearCartUseCase clearCartUseCase,
        MergeGuestCartUseCase mergeGuestCartUseCase)
    {
        _getCartUseCase = getCartUseCase;
        _addCartItemUseCase = addCartItemUseCase;
        _updateCartItemUseCase = updateCartItemUseCase;
        _removeCartItemUseCase = removeCartItemUseCase;
        _clearCartUseCase = clearCartUseCase;
        _mergeGuestCartUseCase = mergeGuestCartUseCase;
    }

    /// <summary>
    /// Obtiene el carrito (del usuario autenticado o del invitado) con todos sus items y el total.
    /// Si no hay carrito, retorna uno vacío.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<CartResponseDto>>> GetCart()
    {
        var cart = await _getCartUseCase.ExecuteAsync(ResolveOwner());
        return Success(cart);
    }

    /// <summary>
    /// Agrega un producto al carrito.
    /// Si el producto ya existe, actualiza la cantidad.
    /// Si no hay carrito, lo crea automáticamente. Para un invitado, el token del carrito nuevo
    /// se devuelve en la respuesta (GuestToken) y en el header X-Cart-Token.
    /// </summary>
    [HttpPost("items")]
    public async Task<ActionResult<ApiResponse<AddCartItemResultDto>>> AddItem(AddCartItemDto dto)
    {
        try
        {
            var result = await _addCartItemUseCase.ExecuteAsync(ResolveOwner(), dto);

            if (result.GuestToken is Guid token)
                Response.Headers[CartTokenHeader] = token.ToString();

            return Success(result);
        }
        catch (InvalidOperationException ex)
        {
            return Failure<AddCartItemResultDto>("CART_ERROR", ex.Message, 400);
        }
    }

    /// <summary>
    /// Actualiza la cantidad de un item del carrito.
    /// </summary>
    [HttpPut("items/{itemId}")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateItem(int itemId, UpdateCartItemDto dto)
    {
        var owner = ResolveOwner();
        if (owner is null)
            return CartTokenRequired();

        try
        {
            await _updateCartItemUseCase.ExecuteAsync(owner, itemId, dto);
            return Success(true);
        }
        catch (InvalidOperationException ex)
        {
            return Failure<bool>("CART_ERROR", ex.Message, 400);
        }
    }

    /// <summary>
    /// Elimina un item del carrito.
    /// </summary>
    [HttpDelete("items/{itemId}")]
    public async Task<ActionResult<ApiResponse<bool>>> RemoveItem(int itemId)
    {
        var owner = ResolveOwner();
        if (owner is null)
            return CartTokenRequired();

        try
        {
            await _removeCartItemUseCase.ExecuteAsync(owner, itemId);
            return Success(true);
        }
        catch (InvalidOperationException ex)
        {
            return Failure<bool>("CART_ERROR", ex.Message, 404);
        }
    }

    /// <summary>
    /// Vacía el carrito completo.
    /// </summary>
    [HttpDelete]
    public async Task<ActionResult<ApiResponse<bool>>> ClearCart()
    {
        var owner = ResolveOwner();
        if (owner is null)
            return CartTokenRequired();

        try
        {
            await _clearCartUseCase.ExecuteAsync(owner);
            return Success(true);
        }
        catch (InvalidOperationException ex)
        {
            return Failure<bool>("CART_ERROR", ex.Message, 400);
        }
    }

    /// <summary>
    /// Fusiona el carrito de invitado (header X-Cart-Token) con el del usuario autenticado.
    /// El frontend debe llamarlo justo después de iniciar sesión o registrarse, y luego
    /// descartar el token de invitado. Retorna el carrito del usuario ya fusionado.
    /// </summary>
    [Authorize]
    [HttpPost("merge")]
    public async Task<ActionResult<ApiResponse<CartResponseDto>>> Merge()
    {
        var guestToken = ReadGuestToken();
        if (guestToken is null)
            return Failure<CartResponseDto>("CART_TOKEN_REQUIRED",
                $"Debes enviar el token del carrito de invitado en el header {CartTokenHeader}.", 400);

        try
        {
            var cart = await _mergeGuestCartUseCase.ExecuteAsync(GetUsuarioId(), guestToken.Value);
            return Success(cart);
        }
        catch (InvalidOperationException ex)
        {
            return Failure<CartResponseDto>("CART_ERROR", ex.Message, 400);
        }
    }

    /// <summary>
    /// Determina el dueño del carrito: el usuario autenticado o, si no hay sesión,
    /// el invitado del header X-Cart-Token. Retorna null si no hay ninguno.
    /// </summary>
    private CartOwner? ResolveOwner()
    {
        if (User.Identity?.IsAuthenticated == true)
            return CartOwner.ForUser(GetUsuarioId());

        return ReadGuestToken() is Guid token ? CartOwner.ForGuest(token) : null;
    }

    private Guid? ReadGuestToken()
    {
        var value = Request.Headers[CartTokenHeader].FirstOrDefault();
        return Guid.TryParse(value, out var token) ? token : null;
    }

    private ActionResult<ApiResponse<bool>> CartTokenRequired()
    {
        return Failure<bool>("CART_TOKEN_REQUIRED",
            $"Inicia sesión o envía el token del carrito en el header {CartTokenHeader}.", 400);
    }

    private int GetUsuarioId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                    ?? User.FindFirst("sub");

        if (claim is null)
            throw new InvalidOperationException("No se pudo obtener el Id del usuario del token.");

        return int.Parse(claim.Value);
    }
}
