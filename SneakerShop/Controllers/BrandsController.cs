using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using SneakerShop.Data;
using SneakerShop.DTOs;
using SneakerShop.Entities;

namespace SneakerShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrandsController : ControllerBase
{
    private readonly AppDbContext _db;
    public BrandsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.Brands.OrderBy(b => b.Name).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var brand = await _db.Brands.FindAsync(id);
        return brand == null ? NotFound() : Ok(brand);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(NameDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) return BadRequest("Name required.");

        var brand = new Brand { Name = dto.Name.Trim() };
        _db.Brands.Add(brand);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = brand.Id }, brand);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, NameDto dto)
    {
        var brand = await _db.Brands.FindAsync(id);
        if (brand == null) return NotFound();

        brand.Name = dto.Name.Trim();
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var brand = await _db.Brands.FindAsync(id);
        if (brand == null) return NotFound();

        _db.Brands.Remove(brand);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
