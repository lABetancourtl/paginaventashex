using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Catalog.Application.Products.Dtos;

namespace PaginaVentasNet.Api.Modules.Cart.Application.Ports;

/// <summary>Consultas de solo lectura sobre los carritos para el panel admin.</summary>
public interface IAdminCartQueries
{
    Task<PagedResultDto<AdminCartListItemDto>> SearchCartsAsync(AdminSearchCartsDto dto, CancellationToken cancellationToken = default);
    Task<AdminCartDetailDto?> GetCartDetailAsync(int cartId, CancellationToken cancellationToken = default);
    Task<AdminCartSummaryDto> GetSummaryAsync(int abandonedDays, CancellationToken cancellationToken = default);
    Task<PagedResultDto<CartDemandItemDto>> GetDemandAsync(AdminSearchCartDemandDto dto, CancellationToken cancellationToken = default);
}
