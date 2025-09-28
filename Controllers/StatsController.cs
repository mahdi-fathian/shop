using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyApp.Api.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class StatsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<StatsController> _logger;

    public StatsController(AppDbContext context, ILogger<StatsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("total-products")]
    public async Task<IActionResult> GetTotalProducts()
    {
        _logger.LogInformation("Getting total products count");
        var count = await _context.Products.CountAsync();
        return Ok(count);
    }

    [HttpGet("total-users")]
    public async Task<IActionResult> GetTotalUsers()
    {
        _logger.LogInformation("Getting total users count");
        var count = await _context.Users.CountAsync();
        return Ok(count);
    }

    [HttpGet("total-categories")]
    public async Task<IActionResult> GetTotalCategories()
    {
        _logger.LogInformation("Getting total categories count");
        var count = await _context.Categories.CountAsync();
        return Ok(count);
    }

    [HttpGet("total-orders")]
    public async Task<IActionResult> GetTotalOrders()
    {
        _logger.LogInformation("Getting total orders count");
        var count = await _context.Orders.CountAsync();
        return Ok(count);
    }

    [HttpGet("total-revenue")]
    public async Task<IActionResult> GetTotalRevenue()
    {
        _logger.LogInformation("Getting total revenue");
        var revenue = await _context.Orders.SumAsync(o => o.TotalAmount);
        return Ok(revenue);
    }
}