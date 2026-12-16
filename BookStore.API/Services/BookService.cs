using System.Linq.Expressions;
using BookStore.API.Data;
using BookStore.API.DTOs;
using BookStore.API.Entities;
using BookStore.API.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _db;

    public BookService(AppDbContext db)
    {
        _db = db;
    }

    internal static readonly Expression<Func<Book, BookDto>> ToDto = b => new BookDto
    {
        Id = b.Id,
        Title = b.Title,
        Author = b.Author,
        Publisher = b.Publisher,
        PublicationYear = b.PublicationYear,
        Price = b.Price,
        DiscountPercentage = b.DiscountPercentage,
        FinalPrice = Math.Round(b.Price * (100 - (b.DiscountPercentage ?? 0)) / 100m, 2),
        IsFlashSale = b.IsFlashSale,
        StockQuantity = b.StockQuantity,
        InStock = b.StockQuantity > 0,
        Rating = b.Rating,
        Asin = b.Asin,
        CoverImageUrl = b.CoverImageUrl,
        CategoryId = b.CategoryId,
        CategoryName = b.Category.Name
    };

    public async Task<PagedResult<BookDto>> GetPagedAsync(BookQueryParameters p, CancellationToken ct = default)
    {
        if (p.MinPrice.HasValue && p.MaxPrice.HasValue && p.MinPrice > p.MaxPrice)
            throw new BadRequestException("minPrice cannot be greater than maxPrice.");

        IQueryable<Book> query = _db.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(p.Search))
        {
            var term = p.Search.Trim();
            query = query.Where(b =>
                b.Title.Contains(term) ||
                b.Author.Contains(term) ||
                b.Publisher.Contains(term));
        }

        if (p.CategoryId.HasValue)
            query = query.Where(b => b.CategoryId == p.CategoryId.Value);

        if (p.MinPrice.HasValue)
        {
            var min = p.MinPrice.Value;
            query = query.Where(b => b.Price * (100 - (b.DiscountPercentage ?? 0)) / 100m >= min);
        }

        if (p.MaxPrice.HasValue)
        {
            var max = p.MaxPrice.Value;
            query = query.Where(b => b.Price * (100 - (b.DiscountPercentage ?? 0)) / 100m <= max);
        }

        if (p.InStock == true)
            query = query.Where(b => b.StockQuantity > 0);

        if (p.IsFlashSale.HasValue)
            query = query.Where(b => b.IsFlashSale == p.IsFlashSale.Value);

        var totalCount = await query.CountAsync(ct);

        query = ApplySorting(query, p);

        var items = await query
            .Skip((p.Page - 1) * p.PageSize)
            .Take(p.PageSize)
            .Select(ToDto)
            .ToListAsync(ct);

        return new PagedResult<BookDto>
        {
            Items = items,
            Page = p.Page,
            PageSize = p.PageSize,
            TotalCount = totalCount
        };
    }

    private static IQueryable<Book> ApplySorting(IQueryable<Book> query, BookQueryParameters p)
    {
        var desc = p.Descending;

        return p.SortBy switch
        {
            BookSortBy.Title => desc
                ? query.OrderByDescending(b => b.Title).ThenBy(b => b.Id)
                : query.OrderBy(b => b.Title).ThenBy(b => b.Id),

            BookSortBy.Price => desc
                ? query.OrderByDescending(b => b.Price * (100 - (b.DiscountPercentage ?? 0)) / 100m).ThenBy(b => b.Id)
                : query.OrderBy(b => b.Price * (100 - (b.DiscountPercentage ?? 0)) / 100m).ThenBy(b => b.Id),

            BookSortBy.Rating => desc
                ? query.OrderByDescending(b => b.Rating).ThenBy(b => b.Id)
                : query.OrderBy(b => b.Rating).ThenBy(b => b.Id),

            BookSortBy.Year => desc
                ? query.OrderByDescending(b => b.PublicationYear).ThenBy(b => b.Id)
                : query.OrderBy(b => b.PublicationYear).ThenBy(b => b.Id),

            _ => desc
                ? query.OrderBy(b => b.Id)
                : query.OrderByDescending(b => b.Id)
        };
    }

    public async Task<BookDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var book = await _db.Books
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync(ct);

        return book ?? throw new NotFoundException("Book not found.");
    }

    public async Task<BookDto> CreateAsync(CreateBookDto dto, CancellationToken ct = default)
    {
        await EnsureCategoryExistsAsync(dto.CategoryId, ct);

        var book = new Book();
        Apply(book, dto);

        _db.Books.Add(book);
        await _db.SaveChangesAsync(ct);

        return await GetByIdAsync(book.Id, ct);
    }

    public async Task<BookDto> UpdateAsync(int id, UpdateBookDto dto, CancellationToken ct = default)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id, ct)
                   ?? throw new NotFoundException("Book not found.");

        await EnsureCategoryExistsAsync(dto.CategoryId, ct);

        Apply(book, dto);
        await _db.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id, ct)
                   ?? throw new NotFoundException("Book not found.");

        if (await _db.OrderItems.AnyAsync(oi => oi.BookId == id, ct))
            throw new ConflictException("This book exists in past orders and cannot be deleted.");

        var cartItems = await _db.CartItems.Where(ci => ci.BookId == id).ToListAsync(ct);
        _db.CartItems.RemoveRange(cartItems);

        var wishlistItems = await _db.WishlistItems.Where(w => w.BookId == id).ToListAsync(ct);
        _db.WishlistItems.RemoveRange(wishlistItems);

        _db.Books.Remove(book);
        await _db.SaveChangesAsync(ct);
    }

    private async Task EnsureCategoryExistsAsync(int categoryId, CancellationToken ct)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == categoryId, ct))
            throw new BadRequestException("Invalid category ID.");
    }

    private static void Apply(Book book, CreateBookDto dto)
    {
        book.Title = dto.Title.Trim();
        book.Author = dto.Author.Trim();
        book.Publisher = dto.Publisher.Trim();
        book.PublicationYear = dto.PublicationYear;
        book.Price = dto.Price;
        book.DiscountPercentage = dto.DiscountPercentage;
        book.IsFlashSale = dto.IsFlashSale;
        book.StockQuantity = dto.StockQuantity;
        book.Rating = dto.Rating;
        book.Asin = dto.Asin;
        book.CoverImageUrl = dto.CoverImageUrl;
        book.CategoryId = dto.CategoryId;
    }
}
