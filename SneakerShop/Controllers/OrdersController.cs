using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using SneakerShop.Auth;
using SneakerShop.Services;

namespace SneakerShop.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orders;
    public OrdersController(OrderService orders) => _orders = orders;

    // Customer: checkout
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout()
    {
        try
        {
            var userId = User.GetUserIdOrThrow();
            var orderId = await _orders.CheckoutAsync(userId);
            return Ok(new { orderId });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // Customer: my orders
    [HttpGet("mine")]
    public async Task<IActionResult> MyOrders()
    {
        var userId = User.GetUserIdOrThrow();
        var list = await _orders.GetMyOrdersAsync(userId);
        return Ok(list);
    }

    // Admin: all orders
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> AllOrders()
    {
        var list = await _orders.GetAllOrdersAsync();
        return Ok(list);
    }

    // Admin: order details
    [Authorize(Roles = "Admin")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _orders.GetOrderByIdAsync(id);
        return order == null ? NotFound() : Ok(order);
    }
}
