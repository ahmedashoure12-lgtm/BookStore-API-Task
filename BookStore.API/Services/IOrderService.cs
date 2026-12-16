using BookStore.API.DTOs;
using BookStore.API.Entities;

namespace BookStore.API.Services;

public interface IOrderService
{
    // العميل
    Task<OrderDto> CheckoutAsync(string userId, CheckoutDto dto, CancellationToken ct = default);
    Task<PagedResult<OrderDto>> GetMyOrdersAsync(string userId, PagingParameters paging, CancellationToken ct = default);
    Task<OrderDto> GetMyOrderAsync(string userId, int orderId, CancellationToken ct = default);
    Task<OrderDto> CancelMyOrderAsync(string userId, int orderId, CancellationToken ct = default);

    // الأدمن
    Task<PagedResult<OrderDto>> GetAllAsync(OrderQueryParameters query, CancellationToken ct = default);
    Task<OrderDto> GetByIdAsync(int orderId, CancellationToken ct = default);
    Task<OrderDto> UpdateStatusAsync(int orderId, OrderStatus newStatus, CancellationToken ct = default);
}
