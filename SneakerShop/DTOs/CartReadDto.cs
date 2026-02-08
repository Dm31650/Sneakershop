namespace SneakerShop.DTOs;

public class CartReadDto
{
    public int CartId { get; set; }
    public List<CartItemReadDto> Items { get; set; } = new();
    public decimal Total { get; set; }
}

public class CartItemReadDto
{
    public int Id { get; set; }
    public int SneakerId { get; set; }
    public string SneakerName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }

    public int SizeId { get; set; }
    public decimal SizeValue { get; set; }

    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}
