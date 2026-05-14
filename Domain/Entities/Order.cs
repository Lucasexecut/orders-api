using OrdersApi.Domain.Enums;

namespace OrdersApi.Domain.Entities;

public class Order
{
    public int Id { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }

    private readonly List<OrderItem> _items = [];
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    protected Order() { }

    public Order(string customerName, IEnumerable<OrderItem> items)
    {
        CustomerName = customerName;
        CreatedAt = DateTime.UtcNow;
        Status = OrderStatus.Created;

        foreach (var item in items)
            _items.Add(item);

        TotalAmount = _items.Sum(i => i.Quantity * i.UnitPrice);
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Canceled)
            throw new InvalidOperationException("Order is already canceled.");

        Status = OrderStatus.Canceled;
    }
}
