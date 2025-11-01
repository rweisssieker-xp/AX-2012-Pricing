using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;
using OrderManagement.API.Services;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesOrdersController : ControllerBase
{
    private readonly OrderManagementDbContext _context;
    private readonly PricingEngine _pricingEngine;
    private readonly PdfService _pdfService;
    private readonly IConfiguration _config;

    public SalesOrdersController(OrderManagementDbContext context, PricingEngine pricingEngine, PdfService pdfService, IConfiguration config)
    {
        _context = context;
        _pricingEngine = pricingEngine;
        _pdfService = pdfService;
        _config = config;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SalesOrderResponse>>> GetOrders(
        [FromQuery] string? customerId = null,
        [FromQuery] SalesOrderStatus? status = null,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 50)
    {
        var query = _context.SalesOrders.AsQueryable();

        if (!string.IsNullOrEmpty(customerId))
            query = query.Where(so => so.CustomerId == customerId);

        if (status.HasValue)
            query = query.Where(so => so.Status == status.Value);

        var orders = await query
            .OrderByDescending(so => so.OrderDate)
            .Skip(skip)
            .Take(take)
            .Include(so => so.Lines)
            .ToListAsync();

        var customers = await _context.Customers
            .Where(c => orders.Select(o => o.CustomerId).Contains(c.CustomerId))
            .ToDictionaryAsync(c => c.CustomerId, c => c.CustomerName);

        var response = orders.Select(so => new SalesOrderResponse
        {
            SalesOrderId = so.SalesOrderId,
            OrderNumber = so.OrderNumber,
            CustomerId = so.CustomerId,
            CustomerName = customers.GetValueOrDefault(so.CustomerId, "Unknown"),
            OrderDate = so.OrderDate,
            Status = so.Status.ToString(),
            Total = so.Total,
            CurrencyCode = so.CurrencyCode,
            Lines = so.Lines.Select(l => new SalesOrderLineResponse
            {
                LineNumber = l.LineNumber,
                ItemId = l.ItemId,
                ItemName = l.ItemName,
                Quantity = l.Quantity,
                UnitId = l.UnitId,
                UnitPrice = l.UnitPrice,
                LineDiscountPercent = l.LineDiscountPercent,
                NetAmount = l.NetAmount,
                TotalAmount = l.TotalAmount
            }).ToList()
        }).ToList();

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SalesOrderResponse>> GetOrder(int id)
    {
        var order = await _context.SalesOrders
            .Include(so => so.Lines)
            .FirstOrDefaultAsync(so => so.SalesOrderId == id);

        if (order == null)
            return NotFound();

        var customer = await _context.Customers.FindAsync(order.CustomerId);

        var response = new SalesOrderResponse
        {
            SalesOrderId = order.SalesOrderId,
            OrderNumber = order.OrderNumber,
            CustomerId = order.CustomerId,
            CustomerName = customer?.CustomerName ?? "Unknown",
            OrderDate = order.OrderDate,
            Status = order.Status.ToString(),
            Total = order.Total,
            CurrencyCode = order.CurrencyCode,
            Lines = order.Lines.Select(l => new SalesOrderLineResponse
            {
                LineNumber = l.LineNumber,
                ItemId = l.ItemId,
                ItemName = l.ItemName,
                Quantity = l.Quantity,
                UnitId = l.UnitId,
                UnitPrice = l.UnitPrice,
                LineDiscountPercent = l.LineDiscountPercent,
                NetAmount = l.NetAmount,
                TotalAmount = l.TotalAmount
            }).ToList()
        };

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<SalesOrderResponse>> CreateOrder([FromBody] CreateSalesOrderRequest request)
    {
        // Validate customer
        var customer = await _context.Customers.FindAsync(request.CustomerId);
        if (customer == null)
            return BadRequest($"Customer {request.CustomerId} not found");

        if (request.Lines == null || !request.Lines.Any())
            return BadRequest("Order must have at least one line");

        // Generate order number
        var orderNumber = await GenerateOrderNumber();

        // Create order
        var order = new SalesOrder
        {
            OrderNumber = orderNumber,
            CustomerId = request.CustomerId,
            OrderDate = DateTime.Today,
            RequestedDeliveryDate = request.RequestedDeliveryDate,
            CurrencyCode = customer.CurrencyCode,
            Notes = request.Notes,
            CreatedBy = "System", // No authentication required
            Status = SalesOrderStatus.Draft
        };

        _context.SalesOrders.Add(order);
        await _context.SaveChangesAsync(); // Save to get SalesOrderId

        // Calculate prices and create lines
        int lineNumber = 1;
        var lineCalculations = new List<SalesOrderLineCalculation>();

        foreach (var lineRequest in request.Lines)
        {
            var item = await _context.Items.FindAsync(lineRequest.ItemId);
            if (item == null)
                continue;

            // Calculate price using AX 2012 pricing engine
            var priceCalc = await _pricingEngine.CalculateLinePrice(
                customer.CustomerId,
                item.ItemId,
                lineRequest.Quantity,
                lineRequest.UnitId,
                customer.CurrencyCode,
                order.OrderDate
            );

            var line = new SalesOrderLine
            {
                SalesOrderId = order.SalesOrderId,
                LineNumber = lineNumber++,
                ItemId = item.ItemId,
                ItemName = item.ItemName,
                Description = item.Description,
                Quantity = lineRequest.Quantity,
                UnitId = lineRequest.UnitId,
                UnitPrice = priceCalc.FinalPrice,
                BasePrice = priceCalc.BasePrice,
                LineDiscountPercent = priceCalc.LineDiscountPercent,
                LineDiscountAmount = priceCalc.LineDiscountAmount,
                RequestedDeliveryDate = lineRequest.RequestedDeliveryDate,
                Status = SalesLineStatus.Open
            };

            // Note: NetAmount and TotalAmount are computed columns in SQL
            _context.SalesOrderLines.Add(line);

            lineCalculations.Add(new SalesOrderLineCalculation
            {
                ItemId = item.ItemId,
                Quantity = lineRequest.Quantity,
                UnitPrice = priceCalc.FinalPrice,
                UnitId = lineRequest.UnitId
            });
        }

        await _context.SaveChangesAsync();

        // Calculate order-level discounts
        var orderDiscounts = await _pricingEngine.CalculateOrderDiscounts(
            customer.CustomerId,
            lineCalculations,
            customer.CurrencyCode,
            order.OrderDate
        );

        // Reload lines to get computed values
        var lines = await _context.SalesOrderLines
            .Where(l => l.SalesOrderId == order.SalesOrderId)
            .ToListAsync();

        // Update order totals
        order.SubTotal = lines.Sum(l => l.NetAmount);
        order.LineDiscountTotal = lines.Sum(l => l.LineDiscountAmount);
        order.MultiLineDiscountTotal = orderDiscounts.MultiLineDiscountAmount;
        order.EndDiscountTotal = orderDiscounts.EndDiscountAmount;
        var taxableBase = order.SubTotal - order.MultiLineDiscountTotal - order.EndDiscountTotal;
        var taxPercent = _config.GetValue<decimal?>("Tax:DefaultPercent") ?? 0m;
        order.TaxTotal = Math.Round(taxableBase * taxPercent, 2);
        order.Total = taxableBase + order.TaxTotal;

        await _context.SaveChangesAsync();

        // Return created order
        return CreatedAtAction(nameof(GetOrder), new { id = order.SalesOrderId }, new SalesOrderResponse
        {
            SalesOrderId = order.SalesOrderId,
            OrderNumber = order.OrderNumber,
            CustomerId = order.CustomerId,
            CustomerName = customer.CustomerName,
            OrderDate = order.OrderDate,
            Status = order.Status.ToString(),
            Total = order.Total,
            CurrencyCode = order.CurrencyCode,
            Lines = lines.Select(l => new SalesOrderLineResponse
            {
                LineNumber = l.LineNumber,
                ItemId = l.ItemId,
                ItemName = l.ItemName,
                Quantity = l.Quantity,
                UnitId = l.UnitId,
                UnitPrice = l.UnitPrice,
                LineDiscountPercent = l.LineDiscountPercent,
                NetAmount = l.NetAmount,
                TotalAmount = l.TotalAmount
            }).ToList()
        });
    }

    [HttpPut("{id}/confirm")]
    public async Task<ActionResult> ConfirmOrder(int id)
    {
        var order = await _context.SalesOrders.FindAsync(id);
        if (order == null)
            return NotFound();

        if (order.Status != SalesOrderStatus.Draft && order.Status != SalesOrderStatus.Pending)
            return BadRequest("Order cannot be confirmed in current status");

        order.Status = SalesOrderStatus.Confirmed;
        order.ModifiedBy = "System"; // No authentication required
        order.ModifiedDate = DateTime.Now;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Order confirmed", orderNumber = order.OrderNumber });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> CancelOrder(int id)
    {
        var order = await _context.SalesOrders.FindAsync(id);
        if (order == null)
            return NotFound();

        if (order.Status == SalesOrderStatus.Delivered || order.Status == SalesOrderStatus.Invoiced)
            return BadRequest("Cannot cancel delivered or invoiced orders");

        order.Status = SalesOrderStatus.Cancelled;
        order.ModifiedBy = "System"; // No authentication required
        order.ModifiedDate = DateTime.Now;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Order cancelled" });
    }

    [HttpGet("{id}/export")]
    public async Task<IActionResult> ExportOrderCsv(int id)
    {
        var order = await _context.SalesOrders
            .Include(o => o.Lines)
            .FirstOrDefaultAsync(o => o.SalesOrderId == id);
        if (order == null) return NotFound();

        var lines = new List<string>
        {
            "LineNumber,ItemId,ItemName,Quantity,UnitId,UnitPrice,LineTotal"
        };
        foreach (var l in order.Lines.OrderBy(l => l.LineNumber))
        {
            var lineTotal = l.Quantity * l.UnitPrice;
            lines.Add(string.Join(',', new[]
            {
                l.LineNumber.ToString(),
                Escape(l.ItemId),
                Escape(l.ItemName),
                l.Quantity.ToString(System.Globalization.CultureInfo.InvariantCulture),
                Escape(l.UnitId),
                l.UnitPrice.ToString(System.Globalization.CultureInfo.InvariantCulture),
                lineTotal.ToString(System.Globalization.CultureInfo.InvariantCulture)
            }));
        }

        var csv = string.Join('\n', lines);
        var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
        return File(bytes, "text/csv", $"{order.OrderNumber}.csv");

        static string Escape(string? v) =>
            v == null ? "" : (v.Contains(',') || v.Contains('"')) ? $"\"{v.Replace("\"", "\"\"")}\"" : v;
    }

    private async Task<string> GenerateOrderNumber()
    {
        var sequence = await _context.Set<NumberSequence>()
            .FirstOrDefaultAsync(ns => ns.SequenceName == "SalesOrder");

        if (sequence == null)
        {
            // Create if doesn't exist
            sequence = new NumberSequence
            {
                SequenceName = "SalesOrder",
                Prefix = "SO-",
                NextNumber = 1,
                Format = "SO-{0:D6}"
            };
            _context.Add(sequence);
        }

        var orderNumber = string.Format(sequence.Format ?? "SO-{0:D6}", sequence.NextNumber);
        sequence.NextNumber++;

        await _context.SaveChangesAsync();

        return orderNumber;
    }

    [HttpGet("{id}/confirmation.pdf")]
    public async Task<IActionResult> GetOrderConfirmationPdf(int id)
    {
        var order = await _context.SalesOrders.FindAsync(id);
        if (order == null) return NotFound();

        var bytes = await _pdfService.GenerateOrderConfirmation(id);
        return File(bytes, "application/pdf", $"{order.OrderNumber}-confirmation.pdf");
    }
}
