using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;

namespace OrderManagement.API.Services;

public class SandboxService
{
    private readonly OrderManagementDbContext _db;
    private readonly IConfiguration _config;
    private readonly ICache _cache; // reuse pricing cache in sandbox contexts if needed
    private readonly ConcurrentDictionary<string, SandboxSnapshot> _sandboxes = new();

    public SandboxService(OrderManagementDbContext db, IConfiguration config, ICache cache)
    {
        _db = db;
        _config = config;
        _cache = cache;
    }

    public async Task<string> CreateSnapshotAsync()
    {
        var snapshot = new SandboxSnapshot
        {
            Customers = await _db.Customers.AsNoTracking().ToListAsync(),
            Items = await _db.Items.AsNoTracking().ToListAsync(),
            TradeAgreements = await _db.TradeAgreements.AsNoTracking().ToListAsync()
        };
        var id = Guid.NewGuid().ToString("N");
        _sandboxes[id] = snapshot;
        return id;
    }

    public async Task<PriceCalculationResult> SimulatePriceAsync(string sandboxId, PriceCalculationRequest req)
    {
        if (!_sandboxes.TryGetValue(sandboxId, out var snap))
            throw new Exception("Sandbox not found");

        var options = new DbContextOptionsBuilder<OrderManagementDbContext>().UseInMemoryDatabase(databaseName: $"sandbox-{sandboxId}").Options;
        using var mem = new OrderManagementDbContext(options);

        // seed in-memory
        if (!mem.Customers.Any())
        {
            mem.Customers.AddRange(snap.Customers);
            mem.Items.AddRange(snap.Items);
            mem.TradeAgreements.AddRange(snap.TradeAgreements);
            await mem.SaveChangesAsync();
        }

        var engine = new PricingEngine(mem, _config, _cache);
        return await engine.CalculateLinePrice(req.CustomerId, req.ItemId, req.Quantity, req.UnitId, "EUR", DateTime.Now);
    }
}

public class SandboxSnapshot
{
    public List<Customer> Customers { get; set; } = new();
    public List<Item> Items { get; set; } = new();
    public List<TradeAgreement> TradeAgreements { get; set; } = new();
}


