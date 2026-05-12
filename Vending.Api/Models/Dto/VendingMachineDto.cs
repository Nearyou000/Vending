namespace Vending.Api.Models.Dto;

public class VendingMachineDto
{
    public int Id { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string PaymentType { get; set; } = string.Empty;
    public decimal TotalRevenue { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;
    public DateTime ManufactureDate { get; set; }
    public DateTime CommissioningDate { get; set; }
    public DateTime LastVerificationDate { get; set; }
    public int VerificationIntervalMonths { get; set; }
    public int ResourceHours { get; set; }
    public DateTime NextMaintenanceDate { get; set; }
    public int MaintenanceTimeHours { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public int? ModemId { get; set; }
}

public class CreateVendingMachineDto
{
    public string Address { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string PaymentType { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;
    public DateTime ManufactureDate { get; set; }
    public DateTime CommissioningDate { get; set; }
    public DateTime LastVerificationDate { get; set; }
    public int VerificationIntervalMonths { get; set; }
    public int ResourceHours { get; set; }
    public DateTime NextMaintenanceDate { get; set; }
    public int MaintenanceTimeHours { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public int? ModemId { get; set; }
    public int? LastVerifierUserId { get; set; }
}