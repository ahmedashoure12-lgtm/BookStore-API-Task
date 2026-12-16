using BookStore.API.Data;
using BookStore.API.DTOs;
using BookStore.API.Entities;
using BookStore.API.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Services;

public class CartService : ICartService
{
    private readonly AppDbContext _db;

    public CartService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<CartDto> GetCartAsync(string userId, CancellationToken ct = default)
    {
        var items = await _db.CartItems
            .AsNoTracking()
            .Where(ci => ci.Cart.UserId == userId)
            .OrderBy(ci => ci.Id)
            .Select(ci => new CartItemDto
            {
                Id = ci.Id,
                BookId = ci.BookId,
                Title = ci.Book.Title,
                CoverImageUrl = ci.Book.CoverImageUrl,
                UnitPrice = Math.Round(ci.Book.Price * (100 - (ci.Book.DiscountPercentage ?? 0)) / 100m, 2),
                Quantity = ci.Quantity,
                StockQuantity = ci.Book.StockQuantity
            })
            .ToListAsync(ct);

        foreach (var item in items)
        {
            item.LineTotal = item.UnitPrice * item.Quantity;
            item.ExceedsStock = item.Quantity > item.StockQuantity;
        }

        return new CartDto { Items = items };
    }

    public async Task<CartDto> AddItemAsync(string userId, AddToCartDto dto, CancellationToken ct = default)
    {
        var stock = await _db.Books
            .AsNoTracking()
            .Where(b => b.Id == dto.BookId)
            .Select(b => (int?)b.StockQuantity)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Book not found.");

        var cart = await GetOrCreateCartAsync(userId, ct);

        var item = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.BookId == dto.BookId, ct);

        var newQuantity = (item?.Quantity ?? 0) + dto.Quantity;
        if (newQuantity > stock)
            throw new BadRequestException($"Only {stock} copies available.");

        if (item is null)
            _db.CartItems.Add(new CartItem { CartId = cart.Id, BookId = dto.BookId, Quantity = newQuantity });
        else
            item.Quantity = newQuantity;

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // طلبين متزامنين على نفس الكتاب (Unique Index على CartId + BookId)
            throw new ConflictException("The cart was modified at the same time. Please retry.");
        }

        return await GetCartAsync(userId, ct);
    }

    public async Task<CartDto> UpdateItemAsync(string userId, int itemId, UpdateCartItemDto dto, CancellationToken ct = default)
    {
        var item = await _db.CartItems
            .Include(ci => ci.Book)
            .FirstOrDefaultAsync(ci => ci.Id == itemId && ci.Cart.UserId == userId, ct)
            ?? throw new NotFoundException("Cart item not found.");

        if (dto.Quantity > item.Book.StockQuantity)
            throw new BadRequestException($"Only {item.Book.StockQuantity} copies available.");

        item.Quantity = dto.Quantity;
        await _db.SaveChangesAsync(ct);

        return await GetCartAsync(userId, ct);
    }

    public async Task<CartDto> RemoveItemAsync(string userId, int itemId, CancellationToken ct = default)
    {
        var item = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.Id == itemId && ci.Cart.UserId == userId, ct)
            ?? throw new NotFoundException("Cart item not found.");

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync(ct);

        return await GetCartAsync(userId, ct);
    }

    public async Task ClearAsync(string userId, CancellationToken ct = default)
    {
        await _db.CartItems
            .Where(ci => ci.Cart.UserId == userId)
            .ExecuteDeleteAsync(ct);
    }

    private async Task<Cart> GetOrCreateCartAsync(string userId, CancellationToken ct)
    {
        var cart = await _db.Carts.FirstOrDefaultAsync(c => c.UserId == userId, ct);
        if (cart is not null)
            return cart;

        cart = new Cart { UserId = userId };
        _db.Carts.Add(cart);

        try
        {
            await _db.SaveChangesAsync(ct);
            return cart;
        }
        catch (DbUpdateException)
        {
            // سلة اتعملت في نفس اللحظة من طلب تاني (Unique Index على UserId)
            _db.Entry(cart).State = EntityState.Detached;
            return await _db.Carts.FirstAsync(c => c.UserId == userId, ct);
        }
    }
}
