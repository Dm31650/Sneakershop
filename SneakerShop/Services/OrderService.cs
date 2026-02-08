using Microsoft.EntityFrameworkCore;

using SneakerShop.Data;
using SneakerShop.DTOs;
using SneakerShop.Entities;

namespace SneakerShop.Services;

public class OrderService
{
    private readonly AppDbContext _db;
    public OrderService(AppDbContext db) => _db = db;

    public async Task<int> CheckoutAsync(string userId)
    {
        // Load cart with everything needed
        var cart = await _db.Carts
            .Include(c => c.Items)
                .ThenInclude(i => i.Sneaker)
            .Include(c => c.Items)
                .ThenInclude(i => i.Size)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null || cart.Items.Count == 0)
            throw new ArgumentException("Cart is empty.");

        // Transaction: reduce stock + create order + clear cart
        await using var tx = await _db.Database.BeginTransactionAsync();

        // Build order
        var order = new Order
        {
            UserId = userId,
            CreatedAtUtc = DateTime.UtcNow
        };

        decimal total = 0m;

        foreach (var item in cart.Items)
        {
            var sneaker = item.Sneaker!;
            var unitPrice = sneaker.Price;

            // Stock row for this sneaker+size
            var stockRow = await _db.SneakerSizes
                .FirstOrDefaultAsync(ss => ss.SneakerId == item.SneakerId && ss.SizeId == item.SizeId);

            if (stockRow == null)
                throw new ArgumentException($"No stock row found for SneakerId={item.SneakerId}, SizeId={item.SizeId}");

            if (item.Quantity > stockRow.Stock)
                throw new ArgumentException($"Not enough stock for {sneaker.Name}. Available: {stockRow.Stock}");

            // Reduce stock
            stockRow.Stock -= item.Quantity;

            var lineTotal = unitPrice * item.Quantity;
            total += lineTotal;

            order.Items.Add(new OrderItem
            {
                SneakerId = item.SneakerId,
                SizeId = item.SizeId,
                UnitPrice = unitPrice,
                Quantity = item.Quantity,
                LineTotal = lineTotal
            });
        }

        order.Total = total;

        _db.Orders.Add(order);

        // Clear cart
        _db.CartItems.RemoveRange(cart.Items);

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return order.Id;
    }

    public async Task<List<OrderReadDto>> GetMyOrdersAsync(string userId)
    {
        var orders = await _db.Orders
            .Include(o => o.Items).ThenInclude(oi => oi.Sneaker)
            .Include(o => o.Items).ThenInclude(oi => oi.Size)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync();

        return orders.Select(MapOrder).ToList();
    }

    public async Task<List<OrderReadDto>> GetAllOrdersAsync()
    {
        var orders = await _db.Orders
            .Include(o => o.Items).ThenInclude(oi => oi.Sneaker)
            .Include(o => o.Items).ThenInclude(oi => oi.Size)
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync();

        return orders.Select(MapOrder).ToList();
    }

    public async Task<OrderReadDto?> GetOrderByIdAsync(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Items).ThenInclude(oi => oi.Sneaker)
            .Include(o => o.Items).ThenInclude(oi => oi.Size)
            .FirstOrDefaultAsync(o => o.Id == id);

        return order == null ? null : MapOrder(order);
    }

    private static OrderReadDto MapOrder(Order o) => new()
    {
        OrderId = o.Id,
        CreatedAtUtc = o.CreatedAtUtc,
        Total = o.Total,
        Items = o.Items.Select(i => new OrderItemReadDto
        {
            SneakerId = i.SneakerId,
            SneakerName = i.Sneaker?.Name ?? "",
            SizeId = i.SizeId,
            SizeValue = i.Size?.Value ?? 0m,
            UnitPrice = i.UnitPrice,
            Quantity = i.Quantity,
            LineTotal = i.LineTotal
        }).ToList()
    };
}
