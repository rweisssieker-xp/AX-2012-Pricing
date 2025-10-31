using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly OrderManagementDbContext _context;

    public CustomersController(OrderManagementDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers([FromQuery] string? search = null)
    {
        var query = _context.Customers.Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c =>
                c.CustomerId.Contains(search) ||
                c.CustomerName.Contains(search) ||
                (c.Email != null && c.Email.Contains(search)));
        }

        var customers = await query
            .OrderBy(c => c.CustomerName)
            .Take(100)
            .ToListAsync();

        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Customer>> GetCustomer(string id)
    {
        var customer = await _context.Customers.FindAsync(id);

        if (customer == null)
            return NotFound();

        return Ok(customer);
    }

    [HttpGet("{id}/credit-status")]
    public async Task<ActionResult> GetCreditStatus(string id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
            return NotFound();

        var openOrders = await _context.SalesOrders
            .Where(so => so.CustomerId == id)
            .Where(so => so.Status != SalesOrderStatus.Cancelled)
            .SumAsync(so => so.Total);

        var creditAvailable = (customer.CreditLimit ?? 0) - openOrders;

        return Ok(new
        {
            customerId = customer.CustomerId,
            customerName = customer.CustomerName,
            creditLimit = customer.CreditLimit,
            openOrdersTotal = openOrders,
            creditAvailable = creditAvailable,
            status = creditAvailable > 0 ? "OK" : "EXCEEDED"
        });
    }
}
