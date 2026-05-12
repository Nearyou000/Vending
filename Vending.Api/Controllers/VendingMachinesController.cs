using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vending.Api.Models.Dto;
using Vending.Core.Entities;
using Vending.Core.Enums;
using Vending.Data.Context;

namespace Vending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class VendingMachinesController : ControllerBase
{
    private readonly VendingDbContext _context;

    public VendingMachinesController(VendingDbContext context)
    {
        _context = context;
    }

    // GET: api/vendingmachines
    [HttpGet]
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10, string? search = null)
    {
        var query = _context.VendingMachines
            .Include(vm => vm.Company)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(vm => vm.Model.Contains(search) || vm.Address.Contains(search));

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(vm => vm.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(vm => new VendingMachineDto
            {
                Id = vm.Id,
                Address = vm.Address,
                Model = vm.Model,
                Manufacturer = vm.Manufacturer,
                PaymentType = vm.PaymentType.ToString(),
                TotalRevenue = vm.TotalRevenue,
                SerialNumber = vm.SerialNumber,
                InventoryNumber = vm.InventoryNumber,
                ManufactureDate = vm.ManufactureDate,
                CommissioningDate = vm.CommissioningDate,
                LastVerificationDate = vm.LastVerificationDate,
                VerificationIntervalMonths = vm.VerificationIntervalMonths,
                ResourceHours = vm.ResourceHours,
                NextMaintenanceDate = vm.NextMaintenanceDate,
                MaintenanceTimeHours = vm.MaintenanceTimeHours,
                Status = vm.Status.ToString(),
                Country = vm.Country,
                CompanyName = vm.Company != null ? vm.Company.Name : null,
                ModemId = vm.ModemId
            })
            .ToListAsync();

        return Ok(new { items, total, page, pageSize });
    }

    // GET: api/vendingmachines/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var vm = await _context.VendingMachines
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (vm == null) return NotFound();

        return Ok(new VendingMachineDto
        {
            Id = vm.Id,
            Address = vm.Address,
            Model = vm.Model,
            Manufacturer = vm.Manufacturer,
            PaymentType = vm.PaymentType.ToString(),
            TotalRevenue = vm.TotalRevenue,
            SerialNumber = vm.SerialNumber,
            InventoryNumber = vm.InventoryNumber,
            ManufactureDate = vm.ManufactureDate,
            CommissioningDate = vm.CommissioningDate,
            LastVerificationDate = vm.LastVerificationDate,
            VerificationIntervalMonths = vm.VerificationIntervalMonths,
            ResourceHours = vm.ResourceHours,
            NextMaintenanceDate = vm.NextMaintenanceDate,
            MaintenanceTimeHours = vm.MaintenanceTimeHours,
            Status = vm.Status.ToString(),
            Country = vm.Country,
            CompanyName = vm.Company?.Name,
            ModemId = vm.ModemId
        });
    }

    // POST: api/vendingmachines
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVendingMachineDto dto)
    {
        if (await _context.VendingMachines.AnyAsync(x => x.SerialNumber == dto.SerialNumber))
            return BadRequest(new { message = "ТА с таким серийным номером уже существует" });

        if (await _context.VendingMachines.AnyAsync(x => x.InventoryNumber == dto.InventoryNumber))
            return BadRequest(new { message = "ТА с таким инвентарным номером уже существует" });

        var machine = new VendingMachine
        {
            Address = dto.Address,
            Model = dto.Model,
            Manufacturer = dto.Manufacturer,
            PaymentType = Enum.Parse<PaymentType>(dto.PaymentType),
            SerialNumber = dto.SerialNumber,
            InventoryNumber = dto.InventoryNumber,
            ManufactureDate = dto.ManufactureDate,
            CommissioningDate = dto.CommissioningDate,
            AddedToSystemDate = DateTime.UtcNow,
            LastVerificationDate = dto.LastVerificationDate,
            VerificationIntervalMonths = dto.VerificationIntervalMonths,
            ResourceHours = dto.ResourceHours,
            NextMaintenanceDate = dto.NextMaintenanceDate,
            MaintenanceTimeHours = dto.MaintenanceTimeHours,
            Status = Enum.Parse<VendingMachineStatus>(dto.Status),
            Country = dto.Country,
            CompanyId = dto.CompanyId,
            ModemId = dto.ModemId,
            LastVerifierUserId = dto.LastVerifierUserId,
            InventoryDate = DateTime.UtcNow,
            TotalRevenue = 0
        };

        _context.VendingMachines.Add(machine);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = machine.Id }, machine);
    }

    // PUT: api/vendingmachines/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateVendingMachineDto dto)
    {
        var machine = await _context.VendingMachines.FindAsync(id);
        if (machine == null) return NotFound();

        if (!string.IsNullOrEmpty(dto.Address)) machine.Address = dto.Address;
        if (!string.IsNullOrEmpty(dto.Model)) machine.Model = dto.Model;
        if (!string.IsNullOrEmpty(dto.Manufacturer)) machine.Manufacturer = dto.Manufacturer;
        if (!string.IsNullOrEmpty(dto.PaymentType)) machine.PaymentType = Enum.Parse<PaymentType>(dto.PaymentType);
        if (!string.IsNullOrEmpty(dto.SerialNumber)) machine.SerialNumber = dto.SerialNumber;
        if (!string.IsNullOrEmpty(dto.InventoryNumber)) machine.InventoryNumber = dto.InventoryNumber;
        if (dto.ManufactureDate != default) machine.ManufactureDate = dto.ManufactureDate;
        if (dto.CommissioningDate != default) machine.CommissioningDate = dto.CommissioningDate;
        if (dto.LastVerificationDate != default) machine.LastVerificationDate = dto.LastVerificationDate;
        if (dto.VerificationIntervalMonths > 0) machine.VerificationIntervalMonths = dto.VerificationIntervalMonths;
        if (dto.ResourceHours > 0) machine.ResourceHours = dto.ResourceHours;
        if (dto.NextMaintenanceDate != default) machine.NextMaintenanceDate = dto.NextMaintenanceDate;
        if (dto.MaintenanceTimeHours > 0) machine.MaintenanceTimeHours = dto.MaintenanceTimeHours;
        if (!string.IsNullOrEmpty(dto.Status)) machine.Status = Enum.Parse<VendingMachineStatus>(dto.Status);
        if (!string.IsNullOrEmpty(dto.Country)) machine.Country = dto.Country;
        if (dto.CompanyId.HasValue) machine.CompanyId = dto.CompanyId.Value;
        if (dto.ModemId.HasValue) machine.ModemId = dto.ModemId.Value;
        if (dto.LastVerifierUserId.HasValue) machine.LastVerifierUserId = dto.LastVerifierUserId.Value;

        await _context.SaveChangesAsync();
        return Ok(machine);
    }

    // DELETE: api/vendingmachines/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var machine = await _context.VendingMachines.FindAsync(id);
        if (machine == null) return NotFound();

        _context.VendingMachines.Remove(machine);
        await _context.SaveChangesAsync();
        return Ok(new { message = "ТА удалён" });
    }

    // POST: api/vendingmachines/{id}/unbind-modem
    [HttpPost("{id}/unbind-modem")]
    public async Task<IActionResult> UnbindModem(int id)
    {
        var machine = await _context.VendingMachines.FindAsync(id);
        if (machine == null) return NotFound();

        machine.ModemId = null; // теперь null вместо -1
        await _context.SaveChangesAsync();
        return Ok(new { message = "Модем отвязан от ТА" });
    }
}