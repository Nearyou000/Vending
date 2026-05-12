namespace Vending.Desktop.Models;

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
    public string Status { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public int? ModemId { get; set; }
    public DateTime ManufactureDate { get; set; }
    public DateTime CommissioningDate { get; set; }
    public DateTime LastVerificationDate { get; set; }
    public int VerificationIntervalMonths { get; set; }
    public int ResourceHours { get; set; }
    public DateTime NextMaintenanceDate { get; set; }
    public int MaintenanceTimeHours { get; set; }
}

public class PagedResponse<T>
{
    public List<T> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class NewsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime PublishDate { get; set; }
}

public class SummaryDto
{
    public decimal AveragePrice { get; set; }
    public decimal TotalRevenue { get; set; }
    public int WorkingCount { get; set; }
    public int OutOfOrderCount { get; set; }
    public int UnderMaintenanceCount { get; set; }
    public int TotalCount { get; set; }
}