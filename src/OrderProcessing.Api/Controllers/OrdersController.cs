using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderProcessing.Core.Data;
using OrderProcessing.Core.Models;

namespace OrderProcessing.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrdersDbContext _db;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(OrdersDbContext db, ILogger<OrdersController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] Order dto)
    {
        dto.Status = OrderStatus.Pending;
        dto.CreatedAt = DateTime.UtcNow;
        _db.Orders.Add(dto);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Order {OrderId} created.", dto.Id);
        return CreatedAtAction(nameof(GetOrder), new { id = dto.Id }, dto);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrder(Guid id)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int size = 20)
    {
        var items = await _db.Orders
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page-1)*size)
            .Take(size)
            .ToListAsync();
        return Ok(items);
    }
}
