using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.API.Entities;

public class OrderItem
{
    public int Id { get; set; }

    public int Quantity { get; set; }

    // بنحفظ سعر الوحدة وقت الشراء عشان لو سعر الكتاب اتغير بعدين في جدول Books ميغيرش تاريخ الطلب القديم
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
}