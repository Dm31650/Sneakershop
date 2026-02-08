namespace SneakerShop.DTOs;

public class OrderReadDto
{
    public int OrderId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public decimal Total { get; set; }
    public List<OrderItemReadDto> Items { get; set; } = new();
}

public class OrderItemReadDto
{
    public int SneakerId { get; set; }
    public string SneakerName { get; set; } = string.Empty;

    public int SizeId { get; set; }
    public decimal SizeValue { get; set; }

    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}
