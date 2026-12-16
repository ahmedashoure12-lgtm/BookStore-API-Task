using System.Linq.Expressions;
using BookStore.API.Data;
using BookStore.API.DTOs;
using BookStore.API.Entities;
using BookStore.API.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Services;

public class PromoCodeService : IPromoCodeService
{
    private readonly AppDbContext _db;

    public PromoCodeService(AppDbContext db)
    {
        _db = db;
    }

    private static readonly Expression<Func<PromoCode, PromoCodeDto>> ToDto = p => new PromoCodeDto
    {
        Id = p.Id,
        Code = p.Code,
        DiscountPercentage = p.DiscountPercentage,
        MinimumOrderAmount = p.MinimumOrderAmount,
        ExpiryDate = p.ExpiryDate,
        IsActive = p.IsActive,
        IsExpired = p.ExpiryDate < DateTime.UtcNow
    };

    public async Task<IReadOnlyList<PromoCodeDto>> GetAllAsync(bool? isActive, CancellationToken ct = default)
    {
        IQueryable<PromoCode> query = _db.PromoCodes.AsNoTracking();

        if (isActive.HasValue)
            query = query.Where(p => p.IsActive == isActive.Value);

        return await query.OrderByDescending(p => p.Id).Select(ToDto).ToListAsync(ct);
    }

    public async Task<PromoCodeDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var promo = await _db.PromoCodes
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync(ct);

        return promo ?? throw new NotFoundException("Promo code not found.");
    }

    public async Task<PromoCodeDto> CreateAsync(CreatePromoCodeDto dto, CancellationToken ct = default)
    {
        var code = dto.Code.Trim().ToUpperInvariant();
        var expiry = ToUtc(dto.ExpiryDate!.Value);

        if (expiry <= DateTime.UtcNow)
            throw new BadRequestException("Expiry date must be in the future.");

        if (await _db.PromoCodes.AnyAsync(p => p.Code == code, ct))
            throw new ConflictException("This promo code already exists.");

        var promo = new PromoCode
        {
            Code = code,
            DiscountPercentage = dto.DiscountPercentage,
            MinimumOrderAmount = dto.MinimumOrderAmount,
            ExpiryDate = expiry,
            IsActive = dto.IsActive
        };

        _db.PromoCodes.Add(promo);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // طلبين متزامنين بنفس الكود (Unique Index على Code)
            throw new ConflictException("This promo code already exists.");
        }

        return await GetByIdAsync(promo.Id, ct);
    }

    public async Task<PromoCodeDto> UpdateAsync(int id, UpdatePromoCodeDto dto, CancellationToken ct = default)
    {
        var promo = await _db.PromoCodes.FirstOrDefaultAsync(p => p.Id == id, ct)
                    ?? throw new NotFoundException("Promo code not found.");

        // في التعديل مسموح بتاريخ قديم، عشان الأدمن يقدر "ينهي" كود فوراً
        promo.DiscountPercentage = dto.DiscountPercentage;
        promo.MinimumOrderAmount = dto.MinimumOrderAmount;
        promo.ExpiryDate = ToUtc(dto.ExpiryDate!.Value);
        promo.IsActive = dto.IsActive;

        await _db.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var promo = await _db.PromoCodes.FirstOrDefaultAsync(p => p.Id == id, ct)
                    ?? throw new NotFoundException("Promo code not found.");

        // آمن حتى لو الكود اتستخدم: الطلبات محفوظ فيها نص الكود مش FK
        _db.PromoCodes.Remove(promo);
        await _db.SaveChangesAsync(ct);
    }

    private static DateTime ToUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
