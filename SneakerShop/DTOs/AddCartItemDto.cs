namespace SneakerShop.DTOs;

public class AddCartItemDto
{
    public int SneakerId { get; set; }
    public int SizeId { get; set; }
    public int Quantity { get; set; }
}
