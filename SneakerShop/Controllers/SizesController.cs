using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using SneakerShop.Data;
using SneakerShop.DTOs;
using SneakerShop.Entities;

namespace SneakerShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SizesController : ControllerBase
{
    private readonly AppDbContext _db;
    public SizesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.Sizes.OrderBy(s => s.Value).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var s = await _db.Sizes.FindAsync(id);
        return s == null ? NotFound() : Ok(s);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(SizeDto dto)
    {
        if (dto.Value <= 0) return BadRequest("Size value must be > 0.");

        var s = new Size { Value = dto.Value };
        _db.Sizes.Add(s);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = s.Id }, s);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await _db.Sizes.FindAsync(id);
        if (s == null) return NotFound();

        _db.Sizes.Remove(s);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
