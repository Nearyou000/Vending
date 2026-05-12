using Vending.Core.Enums;

namespace Vending.Core.Entities;

public class Notification
{
    public int Id { get; set; }
    public int? VendingMachineId { get; set; }
    public VendingMachine? VendingMachine { get; set; }
    public NotificationType Type { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }
}