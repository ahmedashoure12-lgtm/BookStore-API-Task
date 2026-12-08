using BookStore.API.Data;
using BookStore.API.DTOs;
using BookStore.API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var books = await _context.Books
            .Include(b => b.Category)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Publisher = b.Publisher,
                PublicationYear = b.PublicationYear,
                Price = b.Price,
                DiscountPercentage = b.DiscountPercentage,
                IsFlashSale = b.IsFlashSale,
                CategoryId = b.CategoryId,
                CategoryName = b.Category != null ? b.Category.Name : string.Empty
            })
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _context.Books
            .Include(b => b.Category)
            .Where(b => b.Id == id)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Publisher = b.Publisher,
                PublicationYear = b.PublicationYear,
                Price = b.Price,
                DiscountPercentage = b.DiscountPercentage,
                IsFlashSale = b.IsFlashSale,
                CategoryId = b.CategoryId,
                CategoryName = b.Category != null ? b.Category.Name : string.Empty
            })
            .FirstOrDefaultAsync();

        if (book is null)
            return NotFound(new { message = "Book not found." });

        return Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var category = await _context.Categories.FindAsync(dto.CategoryId);
        if (category is null)
            return BadRequest(new { message = "Invalid category ID." });

        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Publisher = dto.Publisher,
            PublicationYear = dto.PublicationYear,
            Price = dto.Price,
            DiscountPercentage = dto.DiscountPercentage,
            IsFlashSale = dto.IsFlashSale,
            CategoryId = dto.CategoryId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        var result = new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Publisher = book.Publisher,
            PublicationYear = book.PublicationYear,
            Price = book.Price,
            DiscountPercentage = book.DiscountPercentage,
            IsFlashSale = book.IsFlashSale,
            CategoryId = book.CategoryId,
            CategoryName = category.Name
        };

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBookDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var book = await _context.Books.FindAsync(id);
        if (book is null)
            return NotFound(new { message = "Book not found." });

        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists)
            return BadRequest(new { message = "Invalid category ID." });

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.Publisher = dto.Publisher;
        book.PublicationYear = dto.PublicationYear;
        book.Price = dto.Price;
        book.DiscountPercentage = dto.DiscountPercentage;
        book.IsFlashSale = dto.IsFlashSale;
        book.CategoryId = dto.CategoryId;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Book updated successfully." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null)
            return NotFound(new { message = "Book not found." });

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Book deleted successfully." });
    }
}