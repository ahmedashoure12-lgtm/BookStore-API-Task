using BookStore.API.DTOs;

namespace BookStore.API.Services;

public interface IWishlistService
{
    Task<PagedResult<BookDto>> GetAsync(string userId, PagingParameters paging, CancellationToken ct = default);
    Task<IReadOnlyList<int>> GetBookIdsAsync(string userId, CancellationToken ct = default);
    Task AddAsync(string userId, int bookId, CancellationToken ct = default);
    Task RemoveAsync(string userId, int bookId, CancellationToken ct = default);
    Task<CartDto> MoveToCartAsync(string userId, int bookId, CancellationToken ct = default);
}
