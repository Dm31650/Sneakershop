

namespace SneakerShop.Entities;

public class SneakerSize
{
    public int SneakerId { get; set; }
    public Sneaker? Sneaker { get; set; }

    public int SizeId { get; set; }
    public Size? Size { get; set; }

    public int Stock { get; set; }
}
