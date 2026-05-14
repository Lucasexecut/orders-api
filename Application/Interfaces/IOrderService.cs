using OrdersApi.Application.DTOs;

namespace OrdersApi.Application.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(CreateOrderRequest request);
    Task<PagedResult<OrderSummaryResponse>> GetPagedAsync(int page, int pageSize);
    Task<OrderResponse> GetByIdAsync(int id);
    Task CancelAsync(int id);
}
