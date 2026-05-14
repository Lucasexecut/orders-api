namespace OrdersApi.Application.DTOs;

public record CreateOrderRequest(
    string CustomerName,
    List<CreateOrderItemRequest> Items
);

public record CreateOrderItemRequest(
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice
);
