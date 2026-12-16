using BookStore.API.DTOs;

namespace BookStore.API.Services;

public interface IPromoCodeService
{
    Task<IReadOnlyList<PromoCodeDto>> GetAllAsync(bool? isActive, CancellationToken ct = default);
    Task<PromoCodeDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PromoCodeDto> CreateAsync(CreatePromoCodeDto dto, CancellationToken ct = default);
    Task<PromoCodeDto> UpdateAsync(int id, UpdatePromoCodeDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
