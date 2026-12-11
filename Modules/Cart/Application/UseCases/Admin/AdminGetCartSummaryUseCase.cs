using PaginaVentasNet.Api.Common.Exceptions;
using PaginaVentasNet.Api.Modules.Cart.Application.Dtos;
using PaginaVentasNet.Api.Modules.Cart.Application.Ports;

namespace PaginaVentasNet.Api.Modules.Cart.Application.UseCases.Admin;

/// <summary>
/// Métricas de los carritos con items: cuántos hay, cuánto valen y cuántos están abandonados
/// (sin actividad hace más de abandonedDays días).
/// </summary>
public class AdminGetCartSummaryUseCase
{
    public const int DefaultAbandonedDays = 7;

    private readonly IAdminCartQueries _queries;

    public AdminGetCartSummaryUseCase(IAdminCartQueries queries)
    {
        _queries = queries;
    }

    public Task<AdminCartSummaryDto> ExecuteAsync(int? abandonedDays, CancellationToken cancellationToken = default)
    {
        var days = abandonedDays ?? DefaultAbandonedDays;

        if (days is < 1 or > 90)
            throw new AppException("INVALID_ABANDONED_DAYS", "abandonedDays debe estar entre 1 y 90.", 400);

        return _queries.GetSummaryAsync(days, cancellationToken);
    }
}
