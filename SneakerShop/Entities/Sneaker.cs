

namespace SneakerShop.Entities;

public class Sneaker
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;

    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

    public List<SneakerCategory> SneakerCategories { get; set; } = new();
    public List<SneakerSize> SneakerSizes { get; set; } = new();
}
