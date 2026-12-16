using System.ComponentModel.DataAnnotations;

namespace BookStore.API.DTOs;

public class PromoCodeDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public int DiscountPercentage { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsActive { get; set; }
    public bool IsExpired { get; set; }
}

// الإعدادات اللي تتعدل. الكود نفسه مبيتغيرش بعد الإنشاء لأن الطلبات القديمة محفوظ فيها نص الكود
public class PromoCodeSettingsDto
{
    [Range(1, 100)]
    public int DiscountPercentage { get; set; }

    [Range(0.01, 1000000)]
    public decimal? MinimumOrderAmount { get; set; }

    // بتتعامل كـ UTC. مثال: 2027-12-31T23:59:59Z
    [Required]
    public DateTime? ExpiryDate { get; set; }

    public bool IsActive { get; set; } = true;
}

public class CreatePromoCodeDto : PromoCodeSettingsDto
{
    [Required]
    [StringLength(30, MinimumLength = 3)]
    [RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Code may contain letters, digits, '-' and '_' only.")]
    public string Code { get; set; } = string.Empty;
}

public class UpdatePromoCodeDto : PromoCodeSettingsDto
{
}
