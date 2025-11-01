using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly OrderManagementDbContext _context;

    public DashboardController(OrderManagementDbContext context)
    {
        _context = context;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsResponse>> GetStats()
    {
        var totalOrders = await _context.SalesOrders.CountAsync();
        var totalRevenue = await _context.SalesOrders
            .Where(o => o.Status != SalesOrderStatus.Cancelled)
            .SumAsync(o => o.Total);
        
        var openOrders = await _context.SalesOrders
            .CountAsync(o => o.Status == SalesOrderStatus.Draft || o.Status == SalesOrderStatus.Pending);
        
        var confirmedOrders = await _context.SalesOrders
            .CountAsync(o => o.Status == SalesOrderStatus.Confirmed || o.Status == SalesOrderStatus.Processing);

        // Revenue by month (last 6 months)
        var sixMonthsAgo = DateTime.Today.AddMonths(-6);
        var revenueByMonth = await _context.SalesOrders
            .Where(o => o.OrderDate >= sixMonthsAgo && o.Status != SalesOrderStatus.Cancelled)
            .GroupBy(o => new { Year = o.OrderDate.Year, Month = o.OrderDate.Month })
            .Select(g => new RevenueByMonth
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Revenue = g.Sum(o => o.Total),
                OrderCount = g.Count()
            })
            .OrderBy(r => r.Year)
            .ThenBy(r => r.Month)
            .ToListAsync();

        // Top customers by revenue (last 30 days)
        var thirtyDaysAgo = DateTime.Today.AddDays(-30);
        var topCustomers = await _context.SalesOrders
            .Where(o => o.OrderDate >= thirtyDaysAgo && o.Status != SalesOrderStatus.Cancelled)
            .GroupBy(o => o.CustomerId)
            .Select(g => new TopCustomer
            {
                CustomerId = g.Key,
                Revenue = g.Sum(o => o.Total),
                OrderCount = g.Count()
            })
            .OrderByDescending(tc => tc.Revenue)
            .Take(5)
            .ToListAsync();

        // Get customer names
        var customerIds = topCustomers.Select(tc => tc.CustomerId).ToList();
        var customers = await _context.Customers
            .Where(c => customerIds.Contains(c.CustomerId))
            .ToDictionaryAsync(c => c.CustomerId, c => c.CustomerName);

        foreach (var topCustomer in topCustomers)
        {
            topCustomer.CustomerName = customers.GetValueOrDefault(topCustomer.CustomerId, "Unknown");
        }

        return Ok(new DashboardStatsResponse
        {
            TotalOrders = totalOrders,
            TotalRevenue = totalRevenue,
            OpenOrders = openOrders,
            ConfirmedOrders = confirmedOrders,
            RevenueByMonth = revenueByMonth,
            TopCustomers = topCustomers
        });
    }
}

public class DashboardStatsResponse
{
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int OpenOrders { get; set; }
    public int ConfirmedOrders { get; set; }
    public List<RevenueByMonth> RevenueByMonth { get; set; } = new();
    public List<TopCustomer> TopCustomers { get; set; } = new();
}

public class RevenueByMonth
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal Revenue { get; set; }
    public int OrderCount { get; set; }
}

public class TopCustomer
{
    public string CustomerId { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public decimal Revenue { get; set; }
    public int OrderCount { get; set; }
}

