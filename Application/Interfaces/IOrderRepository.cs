using OrdersApi.Application.DTOs;
using OrdersApi.Domain.Entities;

namespace OrdersApi.Application.Interfaces;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<Order?> GetByIdAsync(int id);
    Task<PagedResult<OrderSummaryResponse>> GetPagedAsync(int page, int pageSize);
    Task SaveChangesAsync();
}
