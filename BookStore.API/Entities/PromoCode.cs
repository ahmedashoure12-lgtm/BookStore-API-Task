using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.API.Entities;

public class PromoCode
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    // نسبة الخصم مثلاً 15 تعني 15%
    public int DiscountPercentage { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? MinimumOrderAmount { get; set; }

    public DateTime ExpiryDate { get; set; }

    public bool IsActive { get; set; } = true;
}