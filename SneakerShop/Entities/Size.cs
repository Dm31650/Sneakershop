namespace SneakerShop.Entities;

public class Size
{
    public int Id { get; set; }
    public decimal Value { get; set; } // e.g., 40, 41.5
    public List<SneakerSize> SneakerSizes { get; set; } = new();
}
