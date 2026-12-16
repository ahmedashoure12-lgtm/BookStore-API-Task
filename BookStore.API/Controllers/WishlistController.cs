using BookStore.API.DTOs;
using BookStore.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _wishlist;

    public WishlistController(IWishlistService wishlist)
    {
        _wishlist = wishlist;
    }

    // GET /api/wishlist?page=1&pageSize=12
    [HttpGet]
    public async Task<ActionResult<PagedResult<BookDto>>> Get([FromQuery] PagingParameters paging, CancellationToken ct)
        => Ok(await _wishlist.GetAsync(this.GetUserId(), paging, ct));

    // GET /api/wishlist/ids  ->  [3, 7, 12]
    [HttpGet("ids")]
    public async Task<ActionResult<IReadOnlyList<int>>> GetIds(CancellationToken ct)
        => Ok(await _wishlist.GetBookIdsAsync(this.GetUserId(), ct));

    [HttpPut("{bookId:int}")]
    public async Task<IActionResult> Add(int bookId, CancellationToken ct)
    {
        await _wishlist.AddAsync(this.GetUserId(), bookId, ct);
        return NoContent();
    }

    [HttpDelete("{bookId:int}")]
    public async Task<IActionResult> Remove(int bookId, CancellationToken ct)
    {
        await _wishlist.RemoveAsync(this.GetUserId(), bookId, ct);
        return NoContent();
    }

    [HttpPost("{bookId:int}/move-to-cart")]
    public async Task<ActionResult<CartDto>> MoveToCart(int bookId, CancellationToken ct)
        => Ok(await _wishlist.MoveToCartAsync(this.GetUserId(), bookId, ct));
}
