using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;

namespace PaginaVentasNet.Api.Modules.Cart.Application.UseCases.Admin;

/// <summary>
/// Variantes presentes en carritos, de más a menos unidades, frente a su stock actual.
/// Sirve para anticipar quiebres de stock.
/// </summary>
public class AdminGetCartDemandUseCase
{
    private readonly IAdminCartQueries _queries;

    public AdminGetCartDemandUseCase(IAdminCartQueries queries)
    {
        _queries = queries;
    }

    public Task<PagedResultDto<CartDemandItemDto>> ExecuteAsync(AdminSearchCartDemandDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.Page < 1)
            throw new AppException("INVALID_PAGE", "La página debe ser mayor o igual a 1.", 400);

        return _queries.GetDemandAsync(dto, cancellationToken);
    }
}
