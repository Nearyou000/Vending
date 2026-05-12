namespace Vending.Core.Entities;

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? LegalAddress { get; set; }
    public string? Contacts { get; set; }

    public ICollection<VendingMachine> VendingMachines { get; set; } = new List<VendingMachine>();
}