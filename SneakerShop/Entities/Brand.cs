namespace SneakerShop.Entities;

public class Brand
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<Sneaker> Sneakers { get; set; } = new();
}
