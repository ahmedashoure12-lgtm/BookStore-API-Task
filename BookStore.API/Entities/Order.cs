using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.API.Entities;

public class Order
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [MaxLength(500)]
    public string ShippingAddress { get; set; } = string.Empty;

    // كود الخصم اللي اتطبق وقت الشراء (نسخة نصية، مش FK، عشان يفضل ثابت لو الكود اتعدل أو اتحذف)
    [MaxLength(50)]
    public string? PromoCode { get; set; }

    // بيمنع تعديلين متزامنين على نفس الطلب (مثلاً أدمن بيشحن والعميل بيلغي)
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
