namespace SneakerShop.DTOs;

public class SneakerReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;
    public List<string> Categories { get; set; } = new();

    public List<SizeStockDto> Sizes { get; set; } = new();
}

public class SizeStockDto
{
    public decimal Size { get; set; }
    public int Stock { get; set; }
}
