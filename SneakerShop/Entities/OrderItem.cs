

namespace SneakerShop.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int SneakerId { get; set; }
    public Sneaker? Sneaker { get; set; }

    public int SizeId { get; set; }
    public Size? Size { get; set; }

    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}
