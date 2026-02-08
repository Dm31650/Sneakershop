

namespace SneakerShop.Entities;

public class SneakerCategory
{
    public int SneakerId { get; set; }
    public Sneaker? Sneaker { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
