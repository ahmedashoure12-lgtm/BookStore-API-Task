using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.API.Entities;

public class OrderItem
{
    public int Id { get; set; }

    public int Quantity { get; set; }

    // سعر الوحدة بعد الخصم وقت الشراء. لو سعر الكتاب اتغير بعدين، الطلب القديم مايتأثرش
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    // نسخة من عنوان الكتاب وقت الشراء
    [MaxLength(200)]
    public string BookTitle { get; set; } = string.Empty;

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
}
