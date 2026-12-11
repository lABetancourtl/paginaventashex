using PaginaVentasNet.Api.Modules.Orders.Application.Dtos;
using PaginaVentasNet.Api.Modules.Orders.Domain;
using PaginaVentasNet.Api.Modules.Orders.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Orders.Application.Ports;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<Order?> GetEntityByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<OrderResponseDto?> GetByIdAsync(int id, int usuarioId, CancellationToken cancellationToken = default);
    Task<List<OrderResponseDto>> GetByUsuarioIdAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<List<OrderResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<OrderResponseDto>> GetByRefundStatusAsync(RefundStatus status, CancellationToken cancellationToken = default);
    Task SaveChangesAsync();

    /// <summary>
    /// Ejecuta el trabajo en una transacción: si algo falla, no se guarda nada.
    /// Permite varios SaveChangesAsync (p. ej. para obtener el Id del pedido) sin perder la atomicidad.
    /// </summary>
    Task ExecuteInTransactionAsync(Func<Task> work);
}