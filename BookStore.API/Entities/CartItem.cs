namespace BookStore.API.Entities;

public class CartItem
{
    public int Id { get; set; }

    public int Quantity { get; set; }

    // الربط مع السلة Cart
    public int CartId { get; set; }
    public Cart Cart { get; set; } = null!;

    // الربط مع الكتاب Book
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
}