using BookStore.API.DTOs;
using BookStore.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<OrderDto>> Checkout([FromBody] CheckoutDto dto, CancellationToken ct)
    {
        var order = await _orders.CheckoutAsync(this.GetUserId(), dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<OrderDto>>> GetMine([FromQuery] PagingParameters paging, CancellationToken ct)
        => Ok(await _orders.GetMyOrdersAsync(this.GetUserId(), paging, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id, CancellationToken ct)
        => Ok(await _orders.GetMyOrderAsync(this.GetUserId(), id, ct));

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(int id, CancellationToken ct)
        => Ok(await _orders.CancelMyOrderAsync(this.GetUserId(), id, ct));
}
