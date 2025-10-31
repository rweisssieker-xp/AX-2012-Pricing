using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly OrderManagementDbContext _context;

    public ItemsController(OrderManagementDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetItems([FromQuery] string? search = null)
    {
        var query = _context.Items.Where(i => i.IsActive && i.IsSalesItem);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(i =>
                i.ItemId.Contains(search) ||
                i.ItemName.Contains(search) ||
                (i.Description != null && i.Description.Contains(search)));
        }

        var items = await query
            .OrderBy(i => i.ItemName)
            .Take(100)
            .Select(i => new
            {
                i.ItemId,
                i.ItemName,
                i.ItemGroupId,
                i.SalesPrice,
                i.SalesUnitId,
                i.Description
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Item>> GetItem(string id)
    {
        var item = await _context.Items.FindAsync(id);

        if (item == null)
            return NotFound();

        return Ok(item);
    }

    [HttpGet("{id}/inventory")]
    public async Task<ActionResult> GetInventory(string id)
    {
        var inventory = await _context.InventoryOnHand
            .Where(i => i.ItemId == id)
            .ToListAsync();

        var total = inventory.Sum(i => i.QuantityAvailable);

        return Ok(new
        {
            itemId = id,
            totalAvailable = total,
            warehouses = inventory.Select(i => new
            {
                i.WarehouseId,
                i.QuantityOnHand,
                i.QuantityReserved,
                i.QuantityAvailable
            })
        });
    }
}
