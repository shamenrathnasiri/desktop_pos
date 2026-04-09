namespace desktop_pos.Models;

public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal Discount { get; set; }
    public int MaxStock { get; set; }

    public decimal SubTotal => UnitPrice * Quantity;
    public decimal Total => SubTotal - Discount;
}
