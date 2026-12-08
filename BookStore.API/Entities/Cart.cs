namespace BookStore.API.Entities;

public class Cart
{
    public int Id { get; set; }

    // بنربط السلة بالمستخدم (هتبقى String لأن Id في ASP.NET Identity نوعه string)
    public string UserId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // علاقة One-to-Many: السلة فيها أكتر من عنصر (CartItem)
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}