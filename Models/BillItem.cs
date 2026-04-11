namespace desktop_pos.Models;

/// <summary>
/// Represents a single line item on a bill.
/// </summary>
public class BillItem
{
    public int Id { get; set; }
    public int BillId { get; set; }
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; } = 1;
}
