using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Common.Responses;

namespace PaginaVentasNet.Api.Common.Middleware;

/// <summary>
/// Convierte las AppException que lanzan los casos de uso en la respuesta de error estándar
/// (ApiResponse con su código, mensaje y estado HTTP). Así los controladores no repiten try/catch.
/// Es un filtro de MVC y no parte de GlobalExceptionHandler para que estos errores de negocio
/// (404, 409, 400...) no se registren en el log como excepciones no controladas.
/// </summary>
public sealed class AppExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not AppException ex)
            return;

        context.Result = new ObjectResult(ApiResponse<object>.Fail(ex.Code, ex.Message, ex.StatusCode))
        {
            StatusCode = ex.StatusCode
        };
        context.ExceptionHandled = true;
    }
}
