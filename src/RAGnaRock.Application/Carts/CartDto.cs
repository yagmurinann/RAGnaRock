namespace RAGnaRock.Application.Carts;

public class CartItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int Stock { get; set; }

    public decimal LineTotal => Price * Quantity;
}

public class CartDto
{
    public List<CartItemDto> Items { get; set; } = new();

    public decimal Total => Items.Sum(item => item.LineTotal);
}
