using BookStore.API.DTOs;
using BookStore.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers;

[Route("api/admin/promo-codes")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminPromoCodesController : ControllerBase
{
    private readonly IPromoCodeService _promoCodes;

    public AdminPromoCodesController(IPromoCodeService promoCodes)
    {
        _promoCodes = promoCodes;
    }

    // GET /api/admin/promo-codes?isActive=true
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PromoCodeDto>>> GetAll([FromQuery] bool? isActive, CancellationToken ct)
        => Ok(await _promoCodes.GetAllAsync(isActive, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PromoCodeDto>> GetById(int id, CancellationToken ct)
        => Ok(await _promoCodes.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<PromoCodeDto>> Create([FromBody] CreatePromoCodeDto dto, CancellationToken ct)
    {
        var promo = await _promoCodes.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = promo.Id }, promo);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PromoCodeDto>> Update(int id, [FromBody] UpdatePromoCodeDto dto, CancellationToken ct)
        => Ok(await _promoCodes.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _promoCodes.DeleteAsync(id, ct);
        return NoContent();
    }
}
