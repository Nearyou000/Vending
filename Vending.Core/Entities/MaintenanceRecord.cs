namespace Vending.Core.Entities;

public class MaintenanceRecord
{
    public int Id { get; set; }
    public int VendingMachineId { get; set; }
    public VendingMachine VendingMachine { get; set; } = null!;
    public DateTime MaintenanceDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Problems { get; set; }
    public int PerformerUserId { get; set; }
    public User Performer { get; set; } = null!;
}