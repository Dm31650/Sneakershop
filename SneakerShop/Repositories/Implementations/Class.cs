using Microsoft.EntityFrameworkCore;

using SneakerShop.Data;
using SneakerShop.DTOs;
using SneakerShop.Entities;
using SneakerShop.Repositories;

namespace SneakerShop.Repositories;

public class SneakerRepository : ISneakerRepository
{
    private readonly AppDbContext _db;
    public SneakerRepository(AppDbContext db) => _db = db;

    public async Task<List<SneakerReadDto>> GetAllAsync(string? search, int? brandId, int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var q = _db.Sneakers
            .Include(s => s.Brand)
            .Include(s => s.SneakerCategories).ThenInclude(sc => sc.Category)
            .Include(s => s.SneakerSizes).ThenInclude(ss => ss.Size)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(s => s.Name.ToLower().Contains(search.ToLower()));

        if (brandId.HasValue)
            q = q.Where(s => s.BrandId == brandId.Value);

        if (categoryId.HasValue)
            q = q.Where(s => s.SneakerCategories.Any(sc => sc.CategoryId == categoryId.Value));

        if (minPrice.HasValue)
            q = q.Where(s => s.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            q = q.Where(s => s.Price <= maxPrice.Value);

        var list = await q.OrderBy(s => s.Name).ToListAsync();

        return list.Select(MapToReadDto).ToList();
    }

    public async Task<SneakerReadDto?> GetByIdAsync(int id)
    {
        var s = await _db.Sneakers
            .Include(x => x.Brand)
            .Include(x => x.SneakerCategories).ThenInclude(sc => sc.Category)
            .Include(x => x.SneakerSizes).ThenInclude(ss => ss.Size)
            .FirstOrDefaultAsync(x => x.Id == id);

        return s == null ? null : MapToReadDto(s);
    }

    public async Task<int> CreateAsync(SneakerCreateDto dto)
    {
        await ValidateSneakerDto(dto);

        var sneaker = new Sneaker
        {
            Name = dto.Name.Trim(),
            Price = dto.Price,
            Description = dto.Description.Trim(),
            BrandId = dto.BrandId
        };

        // categories
        foreach (var cid in dto.CategoryIds.Distinct())
            sneaker.SneakerCategories.Add(new SneakerCategory { CategoryId = cid });

        // sizes+stock
        foreach (var kv in dto.SizeStock)
            sneaker.SneakerSizes.Add(new SneakerSize { SizeId = kv.Key, Stock = kv.Value });

        _db.Sneakers.Add(sneaker);
        await _db.SaveChangesAsync();
        return sneaker.Id;
    }

    public async Task<bool> UpdateAsync(int id, SneakerUpdateDto dto)
    {
        await ValidateSneakerDto(dto);

        var sneaker = await _db.Sneakers
            .Include(x => x.SneakerCategories)
            .Include(x => x.SneakerSizes)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (sneaker == null) return false;

        sneaker.Name = dto.Name.Trim();
        sneaker.Price = dto.Price;
        sneaker.Description = dto.Description.Trim();
        sneaker.BrandId = dto.BrandId;

        // Replace categories (simple and clear)
        sneaker.SneakerCategories.Clear();
        foreach (var cid in dto.CategoryIds.Distinct())
            sneaker.SneakerCategories.Add(new SneakerCategory { SneakerId = id, CategoryId = cid });

        // Replace sizes+stock
        sneaker.SneakerSizes.Clear();
        foreach (var kv in dto.SizeStock)
            sneaker.SneakerSizes.Add(new SneakerSize { SneakerId = id, SizeId = kv.Key, Stock = kv.Value });

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var sneaker = await _db.Sneakers.FirstOrDefaultAsync(x => x.Id == id);
        if (sneaker == null) return false;

        _db.Sneakers.Remove(sneaker);
        await _db.SaveChangesAsync();
        return true;
    }

    private async Task ValidateSneakerDto(SneakerCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Name is required.");

        if (dto.Price <= 0)
            throw new ArgumentException("Price must be > 0.");

        var brandExists = await _db.Brands.AnyAsync(b => b.Id == dto.BrandId);
        if (!brandExists)
            throw new ArgumentException("Invalid BrandId.");

        if (dto.CategoryIds.Count > 0)
        {
            var validCount = await _db.Categories.CountAsync(c => dto.CategoryIds.Contains(c.Id));
            if (validCount != dto.CategoryIds.Distinct().Count())
                throw new ArgumentException("One or more CategoryIds are invalid.");
        }

        if (dto.SizeStock.Count > 0)
        {
            var sizeIds = dto.SizeStock.Keys.ToList();
            var validSizes = await _db.Sizes.CountAsync(s => sizeIds.Contains(s.Id));
            if (validSizes != sizeIds.Distinct().Count())
                throw new ArgumentException("One or more SizeIds are invalid.");

            if (dto.SizeStock.Any(kv => kv.Value < 0))
                throw new ArgumentException("Stock cannot be negative.");
        }
    }

    private static SneakerReadDto MapToReadDto(Sneaker s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        Price = s.Price,
        Description = s.Description,
        Brand = s.Brand?.Name ?? "",
        Categories = s.SneakerCategories.Select(sc => sc.Category!.Name).ToList(),
        Sizes = s.SneakerSizes
            .OrderBy(ss => ss.Size!.Value)
            .Select(ss => new SizeStockDto { Size = ss.Size!.Value, Stock = ss.Stock })
            .ToList()
    };
}
