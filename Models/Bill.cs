namespace desktop_pos.Models;

/// <summary>
/// Represents a bill/invoice with header information.
/// </summary>
public class Bill
{
    public int Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime BillDate { get; set; } = DateTime.Now;
    public decimal Subtotal { get; set; }
    public decimal Total { get; set; }
    public List<BillItem> Items { get; set; } = new();
}
