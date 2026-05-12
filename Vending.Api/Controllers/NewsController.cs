using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vending.Data.Context;

namespace Vending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NewsController : ControllerBase
{
    private readonly VendingDbContext _context;

    public NewsController(VendingDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var news = await _context.News
            .OrderByDescending(n => n.PublishDate)
            .ToListAsync();
        return Ok(news);
    }
}