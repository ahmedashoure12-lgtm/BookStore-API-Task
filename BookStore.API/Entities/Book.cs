using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.API.Entities;

public class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public string Publisher { get; set; } = string.Empty;

    public int PublicationYear { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int? DiscountPercentage { get; set; }

    public bool IsFlashSale { get; set; }




    public int StockQuantity { get; set; }

    public double Rating { get; set; }

    public string? Asin { get; set; }

    public string? CoverImageUrl { get; set; }

    // Foreign Key يربط الكتاب بالتصنيف
    public int CategoryId { get; set; }

    // Navigation Property للوصول لبيانات التصنيف من الكتاب
    public Category Category { get; set; } = null!;
}