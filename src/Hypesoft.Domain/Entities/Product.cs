namespace Hypesoft.Domain.Entities;

public class Product
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string CategoryId { get; set; } = default!;
    public int Stock { get; set; }
    public bool IsLowStock() => Stock < 10;
}
