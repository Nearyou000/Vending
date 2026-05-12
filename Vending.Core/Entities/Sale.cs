using Vending.Core.Enums;

namespace Vending.Core.Entities;

public class Sale
{
    public int Id { get; set; }
    public int VendingMachineId { get; set; }
    public VendingMachine VendingMachine { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime SaleDateTime { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
}