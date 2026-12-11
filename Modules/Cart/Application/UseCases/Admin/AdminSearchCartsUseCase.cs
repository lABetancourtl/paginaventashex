using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.Ports;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;

namespace PaginaVentasNet.Api.Modules.Cart.Application.UseCases.Admin;

/// <summary>
/// Lista paginada de carritos (de usuarios e invitados) para el admin, con filtros y orden.
/// </summary>
public class AdminSearchCartsUseCase
{
    private readonly IAdminCartQueries _queries;

    public AdminSearchCartsUseCase(IAdminCartQueries queries)
    {
        _queries = queries;
    }

    public Task<PagedResultDto<AdminCartListItemDto>> ExecuteAsync(AdminSearchCartsDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.Page < 1)
            throw new AppException("INVALID_PAGE", "La página debe ser mayor o igual a 1.", 400);

        if (dto.InactiveDays is < 0)
            throw new AppException("INVALID_INACTIVE_DAYS", "Los días sin actividad no pueden ser negativos.", 400);

        return _queries.SearchCartsAsync(dto, cancellationToken);
    }
}
