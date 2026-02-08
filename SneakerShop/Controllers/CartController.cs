using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using SneakerShop.Auth;
using SneakerShop.DTOs;
using SneakerShop.Services;

namespace SneakerShop.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // must be logged in
public class CartController : ControllerBase
{
    private readonly CartService _cart;
    public CartController(CartService cart) => _cart = cart;

    [HttpGet]
    public async Task<IActionResult> GetMyCart()
    {
        var userId = User.GetUserIdOrThrow();
        var dto = await _cart.GetCartDtoAsync(userId);
        return Ok(dto);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(AddCartItemDto dto)
    {
        try
        {
            var userId = User.GetUserIdOrThrow();
            await _cart.AddItemAsync(userId, dto);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("items/{cartItemId:int}")]
    public async Task<IActionResult> RemoveItem(int cartItemId)
    {
        var userId = User.GetUserIdOrThrow();
        var ok = await _cart.RemoveItemAsync(userId, cartItemId);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> Clear()
    {
        var userId = User.GetUserIdOrThrow();
        await _cart.ClearCartAsync(userId);
        return NoContent();
    }
}
