using System.ComponentModel.DataAnnotations;
using BookStore.API.Entities;

namespace BookStore.API.DTOs;

public class CheckoutDto
{
    [Required]
    [MinLength(10)]
    [MaxLength(500)]
    public string ShippingAddress { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? PromoCode { get; set; }
}

public class UpdateOrderStatusDto
{
    [Required]
    public OrderStatus? Status { get; set; }
}

public class OrderItemDto
{
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class OrderDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public OrderStatus Status { get; set; }
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string? PromoCode { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
}

public class PagingParameters
{
    private const int MaxPageSize = 50;

    private int _page = 1;
    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    private int _pageSize = 10;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value < 1 ? 10 : Math.Min(value, MaxPageSize);
    }
}

public class OrderQueryParameters : PagingParameters
{
    public OrderStatus? Status { get; set; }

    // للأدمن بس
    public string? UserId { get; set; }
}
