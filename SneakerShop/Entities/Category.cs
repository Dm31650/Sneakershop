namespace SneakerShop.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<SneakerCategory> SneakerCategories { get; set; } = new();
}
