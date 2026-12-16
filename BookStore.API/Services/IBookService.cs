using BookStore.API.DTOs;

namespace BookStore.API.Services;

public interface IBookService
{
    Task<PagedResult<BookDto>> GetPagedAsync(BookQueryParameters query, CancellationToken ct = default);
    Task<BookDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<BookDto> CreateAsync(CreateBookDto dto, CancellationToken ct = default);
    Task<BookDto> UpdateAsync(int id, UpdateBookDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
