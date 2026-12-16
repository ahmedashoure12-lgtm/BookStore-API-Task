using System.ComponentModel.DataAnnotations;

namespace BookStore.API.DTOs;

public class AddToCartDto
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }

    [Range(1, 99)]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDto
{
    [Range(1, 99)]
    public int Quantity { get; set; }
}

public class CartItemDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
    public int StockQuantity { get; set; }

    // true لو الكمية المطلوبة أكبر من المتاح حالياً (الفرونت يعرض تحذير)
    public bool ExceedsStock { get; set; }
}

public class CartDto
{
    public List<CartItemDto> Items { get; set; } = new();
    public int TotalItems => Items.Sum(i => i.Quantity);
    public decimal SubTotal => Items.Sum(i => i.LineTotal);
}
