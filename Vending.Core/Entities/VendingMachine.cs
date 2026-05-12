using System.Security.Cryptography;
using Vending.Core.Enums;

namespace Vending.Core.Entities;

public class VendingMachine
{
    public int Id { get; set; }

    // Локация
    public string Address { get; set; } = string.Empty;
    public string? LocationDescription { get; set; }

    // Модель и производитель
    public string Model { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;

    // Тип оплаты
    public PaymentType PaymentType { get; set; }

    // Доход
    public decimal TotalRevenue { get; set; }

    // Серийный и инвентарный номера (уникальные)
    public string SerialNumber { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;

    // Даты
    public DateTime ManufactureDate { get; set; }
    public DateTime CommissioningDate { get; set; }
    public DateTime AddedToSystemDate { get; set; }
    public DateTime LastVerificationDate { get; set; }
    public int VerificationIntervalMonths { get; set; }
    public DateTime? NextVerificationDate { get; set; } // вычисляемое
    public DateTime NextMaintenanceDate { get; set; }
    public DateTime InventoryDate { get; set; }

    // Ресурс и обслуживание
    public int ResourceHours { get; set; }
    public int MaintenanceTimeHours { get; set; }

    // Статус
    public VendingMachineStatus Status { get; set; }

    // Страна
    public string Country { get; set; } = string.Empty;

    // Связи
    public int? LastVerifierUserId { get; set; }
    public User? LastVerifier { get; set; }

    public int? CompanyId { get; set; }
    public Company? Company { get; set; }

    public int? ModemId { get; set; }
    public Modem? Modem { get; set; }

    // Навигационные свойства
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
}