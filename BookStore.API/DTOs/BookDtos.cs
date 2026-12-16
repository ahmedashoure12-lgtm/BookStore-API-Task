using System.ComponentModel.DataAnnotations;

namespace BookStore.API.DTOs;

public enum BookSortBy
{
    Newest = 0,
    Title = 1,
    Price = 2,
    Rating = 3,
    Year = 4
}

public class BookQueryParameters
{
    private const int MaxPageSize = 50;

    // بحث نصي في العنوان والمؤلف والناشر
    public string? Search { get; set; }
    public int? CategoryId { get; set; }

    // الفلترة بالسعر بتتم على السعر بعد الخصم
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public bool? InStock { get; set; }
    public bool? IsFlashSale { get; set; }

    public BookSortBy SortBy { get; set; } = BookSortBy.Newest;
    public bool Descending { get; set; }

    private int _page = 1;
    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    private int _pageSize = 12;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value < 1 ? 12 : Math.Min(value, MaxPageSize);
    }
}

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public decimal Price { get; set; }
    public int? DiscountPercentage { get; set; }
    public decimal FinalPrice { get; set; }
    public bool IsFlashSale { get; set; }
    public int StockQuantity { get; set; }
    public bool InStock { get; set; }
    public double Rating { get; set; }
    public string? Asin { get; set; }
    public string? CoverImageUrl { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}

public class CreateBookDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Publisher { get; set; } = string.Empty;

    [Range(1000, 3000)]
    public int PublicationYear { get; set; }

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(0, 100)]
    public int? DiscountPercentage { get; set; }

    public bool IsFlashSale { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    [Range(0, 5)]
    public double Rating { get; set; }

    [MaxLength(20)]
    public string? Asin { get; set; }

    [MaxLength(500)]
    [Url]
    public string? CoverImageUrl { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}

// نفس حقول الإنشاء، فبنرث منها بدل التكرار
public class UpdateBookDto : CreateBookDto
{
}
