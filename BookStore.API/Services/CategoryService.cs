using System.Linq.Expressions;
using BookStore.API.Data;
using BookStore.API.DTOs;
using BookStore.API.Entities;
using BookStore.API.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db)
    {
        _db = db;
    }

    private static readonly Expression<Func<Category, CategoryDto>> ToDto = c => new CategoryDto
    {
        Id = c.Id,
        Name = c.Name,
        BookCount = c.Books.Count
    };

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct = default)
        => await _db.Categories.AsNoTracking().OrderBy(c => c.Name).Select(ToDto).ToListAsync(ct);

    public async Task<CategoryDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var category = await _db.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync(ct);

        return category ?? throw new NotFoundException("Category not found.");
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto, CancellationToken ct = default)
    {
        var name = dto.Name.Trim();

        if (await _db.Categories.AnyAsync(c => c.Name == name, ct))
            throw new ConflictException("A category with this name already exists.");

        var category = new Category { Name = name };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync(ct);

        return await GetByIdAsync(category.Id, ct);
    }

    public async Task<CategoryDto> UpdateAsync(int id, UpdateCategoryDto dto, CancellationToken ct = default)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct)
                       ?? throw new NotFoundException("Category not found.");

        var name = dto.Name.Trim();

        if (await _db.Categories.AnyAsync(c => c.Name == name && c.Id != id, ct))
            throw new ConflictException("A category with this name already exists.");

        category.Name = name;
        await _db.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct)
                       ?? throw new NotFoundException("Category not found.");

        if (await _db.Books.AnyAsync(b => b.CategoryId == id, ct))
            throw new ConflictException("This category still has books. Move or delete them first.");

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync(ct);
    }
}
