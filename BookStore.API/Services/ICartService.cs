using BookStore.API.DTOs;

namespace BookStore.API.Services;

public interface ICartService
{
    Task<CartDto> GetCartAsync(string userId, CancellationToken ct = default);
    Task<CartDto> AddItemAsync(string userId, AddToCartDto dto, CancellationToken ct = default);
    Task<CartDto> UpdateItemAsync(string userId, int itemId, UpdateCartItemDto dto, CancellationToken ct = default);
    Task<CartDto> RemoveItemAsync(string userId, int itemId, CancellationToken ct = default);
    Task ClearAsync(string userId, CancellationToken ct = default);
}
