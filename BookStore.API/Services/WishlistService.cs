using BookStore.API.Data;
using BookStore.API.DTOs;
using BookStore.API.Entities;
using BookStore.API.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Services;

public class WishlistService : IWishlistService
{
    private readonly AppDbContext _db;
    private readonly ICartService _cart;

    public WishlistService(AppDbContext db, ICartService cart)
    {
        _db = db;
        _cart = cart;
    }

    public async Task<PagedResult<BookDto>> GetAsync(string userId, PagingParameters paging, CancellationToken ct = default)
    {
        var query = _db.WishlistItems.AsNoTracking().Where(w => w.UserId == userId);

        var total = await query.CountAsync(ct);

        // الأحدث إضافة أولاً، وبنستخدم نفس الـ Projection بتاع الكتب عشان الشكل يبقى واحد في كل الـ API
        var items = await query
            .OrderByDescending(w => w.AddedAt)
            .ThenByDescending(w => w.Id)
            .Skip((paging.Page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .Select(w => w.Book)
            .Select(BookService.ToDto)
            .ToListAsync(ct);

        return new PagedResult<BookDto>
        {
            Items = items,
            Page = paging.Page,
            PageSize = paging.PageSize,
            TotalCount = total
        };
    }

    // للفرونت: يعرف أي كتب في الـ Wishlist فيلوّن القلب في صفحة الكتالوج بطلب واحد
    public async Task<IReadOnlyList<int>> GetBookIdsAsync(string userId, CancellationToken ct = default)
        => await _db.WishlistItems
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .Select(w => w.BookId)
            .ToListAsync(ct);

    public async Task AddAsync(string userId, int bookId, CancellationToken ct = default)
    {
        if (!await _db.Books.AnyAsync(b => b.Id == bookId, ct))
            throw new NotFoundException("Book not found.");

        // Idempotent: لو الكتاب موجود بالفعل مفيش خطأ
        if (await _db.WishlistItems.AnyAsync(w => w.UserId == userId && w.BookId == bookId, ct))
            return;

        _db.WishlistItems.Add(new WishlistItem { UserId = userId, BookId = bookId });

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // طلبين متزامنين (Unique Index على UserId + BookId)، والنتيجة النهائية هي المطلوبة
        }
    }

    public async Task RemoveAsync(string userId, int bookId, CancellationToken ct = default)
    {
        // Idempotent برضه: حذف كتاب مش موجود مش خطأ
        await _db.WishlistItems
            .Where(w => w.UserId == userId && w.BookId == bookId)
            .ExecuteDeleteAsync(ct);
    }

    public async Task<CartDto> MoveToCartAsync(string userId, int bookId, CancellationToken ct = default)
    {
        if (!await _db.WishlistItems.AnyAsync(w => w.UserId == userId && w.BookId == bookId, ct))
            throw new NotFoundException("This book is not in your wishlist.");

        // لو المخزون مش كفاية، AddItemAsync بترمي BadRequestException والكتاب بيفضل في الـ Wishlist
        var cart = await _cart.AddItemAsync(userId, new AddToCartDto { BookId = bookId, Quantity = 1 }, ct);

        await RemoveAsync(userId, bookId, ct);
        return cart;
    }
}
