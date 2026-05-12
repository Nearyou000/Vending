namespace Vending.Core.Entities;

public class Modem
{
    public int Id { get; set; }
    public string? SimNumber { get; set; }
    public string? Imei { get; set; }
    public bool IsBound { get; set; } = true;

    public ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}