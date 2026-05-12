namespace Vending.Core.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int MinStock { get; set; }
    public decimal AvgDailySales { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}