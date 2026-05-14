using OrdersApi.Application.DTOs;
using OrdersApi.Application.Interfaces;
using OrdersApi.Domain.Entities;

namespace OrdersApi.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly IEventPublisher _publisher;

    public OrderService(IOrderRepository repository, IEventPublisher publisher)
    {
        _repository = repository;
        _publisher = publisher;
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName))
            throw new ArgumentException("Customer name is required.");

        if (request.Items is null || request.Items.Count == 0)
            throw new ArgumentException("Order must have at least one item.");

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
                throw new ArgumentException($"Item '{item.ProductName}' must have a quantity greater than zero.");

            if (item.UnitPrice <= 0)
                throw new ArgumentException($"Item '{item.ProductName}' must have a unit price greater than zero.");
        }

        var items = request.Items.Select(i =>
            new OrderItem(i.ProductId, i.ProductName, i.Quantity, i.UnitPrice));

        var order = new Order(request.CustomerName, items);

        await _repository.AddAsync(order);
        await _repository.SaveChangesAsync();

        await _publisher.PublishAsync("order.created", new
        {
            order.Id,
            order.CustomerName,
            order.TotalAmount,
            order.CreatedAt
        });

        return ToResponse(order);
    }

    public async Task<PagedResult<OrderSummaryResponse>> GetPagedAsync(int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize is < 1 or > 100) pageSize = 10;

        return await _repository.GetPagedAsync(page, pageSize);
    }

    public async Task<OrderResponse> GetByIdAsync(int id)
    {
        var order = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Order {id} not found.");

        return ToResponse(order);
    }

    public async Task CancelAsync(int id)
    {
        var order = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Order {id} not found.");

        order.Cancel();

        await _repository.SaveChangesAsync();
    }

    private static OrderResponse ToResponse(Order order) =>
        new(
            order.Id,
            order.CustomerName,
            order.CreatedAt,
            order.Status.ToString(),
            order.TotalAmount,
            order.Items
                .Select(i => new OrderItemResponse(i.ProductId, i.ProductName, i.Quantity, i.UnitPrice))
                .ToList()
        );
}
