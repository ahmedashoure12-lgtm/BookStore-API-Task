using System.ComponentModel.DataAnnotations;

namespace BookStore.API.DTOs;

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public decimal Price { get; set; }
    public int? DiscountPercentage { get; set; }
    public bool IsFlashSale { get; set; }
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

    [Required]
    public int PublicationYear { get; set; }

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(0, 100)]
    public int? DiscountPercentage { get; set; }

    public bool IsFlashSale { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}

public class UpdateBookDto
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

    [Required]
    public int PublicationYear { get; set; }

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(0, 100)]
    public int? DiscountPercentage { get; set; }

    public bool IsFlashSale { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}