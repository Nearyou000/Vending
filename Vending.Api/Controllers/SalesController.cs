using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vending.Data.Context;

namespace Vending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly VendingDbContext _context;

    public SalesController(VendingDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sales = await _context.Sales
            .Include(s => s.Product)
            .Include(s => s.VendingMachine)
            .OrderByDescending(s => s.SaleDateTime)
            .Take(100)
            .ToListAsync();
        return Ok(sales);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var sale = await _context.Sales
            .Include(s => s.Product)
            .Include(s => s.VendingMachine)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (sale == null) return NotFound();
        return Ok(sale);
    }
}