using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SneakerShop.DTOs;
using SneakerShop.Repositories;

namespace SneakerShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SneakersController : ControllerBase
{
    private readonly ISneakerRepository _repo;
    public SneakersController(ISneakerRepository repo) => _repo = repo;

    // Public browsing (customer can view without token if you want; or keep [Authorize] if rubric requires)
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int? brandId, [FromQuery] int? categoryId,
                                            [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice)
    {
        var data = await _repo.GetAllAsync(search, brandId, categoryId, minPrice, maxPrice);
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var s = await _repo.GetByIdAsync(id);
        return s == null ? NotFound() : Ok(s);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SneakerCreateDto dto)
    {
        try
        {
            var id = await _repo.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SneakerUpdateDto dto)
    {
        try
        {
            var ok = await _repo.UpdateAsync(id, dto);
            return ok ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _repo.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
