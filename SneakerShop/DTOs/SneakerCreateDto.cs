namespace SneakerShop.DTOs;

public class SneakerCreateDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;

    public int BrandId { get; set; }
    public List<int> CategoryIds { get; set; } = new();

    
    public Dictionary<int, int> SizeStock { get; set; } = new();
}
