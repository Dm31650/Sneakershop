using Microsoft.EntityFrameworkCore;

using SneakerShop.Data;
using SneakerShop.DTOs;
using SneakerShop.Entities;

namespace SneakerShop.Services;

public class CartService
{
    private readonly AppDbContext _db;
    public CartService(AppDbContext db) => _db = db;

    public async Task<Cart> GetOrCreateCartAsync(string userId)
    {
        var cart = await _db.Carts.Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart != null) return cart;

        cart = new Cart { UserId = userId };
        _db.Carts.Add(cart);
        await _db.SaveChangesAsync();
        return cart;
    }

    public async Task<CartReadDto> GetCartDtoAsync(string userId)
    {
        var cart = await _db.Carts
            .Include(c => c.Items)
                .ThenInclude(i => i.Sneaker)
            .Include(c => c.Items)
                .ThenInclude(i => i.Size)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
            return new CartReadDto { CartId = 0, Items = new(), Total = 0 };

        var items = cart.Items.Select(i =>
        {
            var unit = i.Sneaker?.Price ?? 0m;
            var line = unit * i.Quantity;

            return new CartItemReadDto
            {
                Id = i.Id,
                SneakerId = i.SneakerId,
                SneakerName = i.Sneaker?.Name ?? "",
                UnitPrice = unit,
                SizeId = i.SizeId,
                SizeValue = i.Size?.Value ?? 0m,
                Quantity = i.Quantity,
                LineTotal = line
            };
        }).ToList();

        return new CartReadDto
        {
            CartId = cart.Id,
            Items = items,
            Total = items.Sum(x => x.LineTotal)
        };
    }

    public async Task AddItemAsync(string userId, AddCartItemDto dto)
    {
        if (dto.Quantity <= 0) throw new ArgumentException("Quantity must be > 0.");

        // Validate sneaker exists
        var sneaker = await _db.Sneakers.FirstOrDefaultAsync(s => s.Id == dto.SneakerId);
        if (sneaker == null) throw new ArgumentException("Invalid SneakerId.");

        // Validate size exists
        var sizeExists = await _db.Sizes.AnyAsync(s => s.Id == dto.SizeId);
        if (!sizeExists) throw new ArgumentException("Invalid SizeId.");

        // Validate stock exists for this sneaker+size
        var stockRow = await _db.SneakerSizes
            .FirstOrDefaultAsync(ss => ss.SneakerId == dto.SneakerId && ss.SizeId == dto.SizeId);

        if (stockRow == null) throw new ArgumentException("This sneaker does not have this size.");
        if (stockRow.Stock <= 0) throw new ArgumentException("Out of stock for this size.");

        var cart = await GetOrCreateCartAsync(userId);

        // If same sneaker+size already in cart, increment
        var existing = await _db.CartItems.FirstOrDefaultAsync(i =>
            i.CartId == cart.Id && i.SneakerId == dto.SneakerId && i.SizeId == dto.SizeId);

        var desiredQty = dto.Quantity + (existing?.Quantity ?? 0);
        if (desiredQty > stockRow.Stock)
            throw new ArgumentException($"Not enough stock. Available: {stockRow.Stock}");

        if (existing == null)
        {
            _db.CartItems.Add(new CartItem
            {
                CartId = cart.Id,
                SneakerId = dto.SneakerId,
                SizeId = dto.SizeId,
                Quantity = dto.Quantity
            });
        }
        else
        {
            existing.Quantity = desiredQty;
        }

        await _db.SaveChangesAsync();
    }

    public async Task<bool> RemoveItemAsync(string userId, int cartItemId)
    {
        var cart = await _db.Carts.FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null) return false;

        var item = await _db.CartItems.FirstOrDefaultAsync(i => i.Id == cartItemId && i.CartId == cart.Id);
        if (item == null) return false;

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task ClearCartAsync(string userId)
    {
        var cart = await _db.Carts.FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null) return;

        var items = await _db.CartItems.Where(i => i.CartId == cart.Id).ToListAsync();
        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync();
    }
}
