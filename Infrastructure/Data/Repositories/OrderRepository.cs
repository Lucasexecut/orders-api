using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OrdersApi.Application.DTOs;
using OrdersApi.Application.Interfaces;
using OrdersApi.Domain.Entities;

namespace OrdersApi.Infrastructure.Data.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;
    private readonly string _connectionString;

    public OrderRepository(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task AddAsync(Order order) =>
        await _context.Orders.AddAsync(order);

    public async Task<Order?> GetByIdAsync(int id) =>
        await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<PagedResult<OrderSummaryResponse>> GetPagedAsync(int page, int pageSize)
    {
        var offset = (page - 1) * pageSize;

        const string sql = """
            SELECT COUNT(*) FROM Orders;

            SELECT Id, CustomerName, CreatedAt, Status, TotalAmount
            FROM Orders
            ORDER BY CreatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        await using var connection = new SqlConnection(_connectionString);

        using var multi = await connection.QueryMultipleAsync(sql, new { Offset = offset, PageSize = pageSize });

        var total = await multi.ReadFirstAsync<int>();
        var items = await multi.ReadAsync<OrderSummaryResponse>();

        return new PagedResult<OrderSummaryResponse>(items, page, pageSize, total);
    }

    public async Task SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}
