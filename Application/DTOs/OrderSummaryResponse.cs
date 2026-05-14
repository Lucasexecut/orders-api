namespace OrdersApi.Application.DTOs;

public record OrderSummaryResponse(
    int Id,
    string CustomerName,
    DateTime CreatedAt,
    string Status,
    decimal TotalAmount
);
