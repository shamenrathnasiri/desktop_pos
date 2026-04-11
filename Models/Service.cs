namespace desktop_pos.Models;

/// <summary>
/// Represents a service offered (e.g. Haircut, Beard Trim).
/// </summary>
public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
}
