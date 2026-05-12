using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vending.Data.Context;

namespace Vending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaintenanceController : ControllerBase
{
    private readonly VendingDbContext _context;

    public MaintenanceController(VendingDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var records = await _context.MaintenanceRecords
            .Include(m => m.VendingMachine)
            .Include(m => m.Performer)
            .OrderByDescending(m => m.MaintenanceDate)
            .ToListAsync();
        return Ok(records);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var record = await _context.MaintenanceRecords
            .Include(m => m.VendingMachine)
            .Include(m => m.Performer)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (record == null) return NotFound();
        return Ok(record);
    }
}