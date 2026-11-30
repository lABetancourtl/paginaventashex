using PaginaVentasNet.Api.Modules.Orders.Application.Dtos;
using PaginaVentasNet.Api.Modules.Orders.Domain;
using PaginaVentasNet.Api.Modules.Orders.Domain.Enums;

namespace PaginaVentasNet.Api.Modules.Orders.Application.Ports;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<Order?> GetEntityByIdAsync(int id);
    Task<OrderResponseDto?> GetByIdAsync(int id, int usuarioId);
    Task<List<OrderResponseDto>> GetByUsuarioIdAsync(int usuarioId);
    Task<List<OrderResponseDto>> GetAllAsync();
    Task<List<OrderResponseDto>> GetByRefundStatusAsync(RefundStatus status);
    Task SaveChangesAsync();

    /// <summary>
    /// Ejecuta el trabajo en una transacción: si algo falla, no se guarda nada.
    /// Permite varios SaveChangesAsync (p. ej. para obtener el Id del pedido) sin perder la atomicidad.
    /// </summary>
    Task ExecuteInTransactionAsync(Func<Task> work);
}