namespace OrdersApi.Application.DTOs;

public record OrderResponse(
    int Id,
    string CustomerName,
    DateTime CreatedAt,
    string Status,
    decimal TotalAmount,
    List<OrderItemResponse> Items
);

public record OrderItemResponse(
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice
);
