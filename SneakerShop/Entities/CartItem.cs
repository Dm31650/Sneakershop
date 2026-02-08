

namespace SneakerShop.Entities;

public class CartItem
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public Cart? Cart { get; set; }

    public int SneakerId { get; set; }
    public Sneaker? Sneaker { get; set; }

    public int SizeId { get; set; }
    public Size? Size { get; set; }

    public int Quantity { get; set; }
}
