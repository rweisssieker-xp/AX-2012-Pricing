using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;

namespace OrderManagement.API.Services;

public class RecommendationsService
{
    private readonly OrderManagementDbContext _db;
    private readonly PricingEngine _engine;

    public RecommendationsService(OrderManagementDbContext db, PricingEngine engine)
    {
        _db = db;
        _engine = engine;
    }

    public async Task<List<Recommendation>> GetRecommendations(string customerId, string itemId, decimal quantity, string unitId, string currencyCode, DateTime date)
    {
        var item = await _db.Items.AsNoTracking().FirstOrDefaultAsync(i => i.ItemId == itemId);
        if (item == null) return new();

        // Candidate pool: same group items (substitutes) + group top sellers (simple heuristic)
        var candidates = await _db.Items.AsNoTracking()
            .Where(i => i.IsActive && i.IsSalesItem)
            .Where(i => i.ItemGroupId == item.ItemGroupId || i.ItemId == item.ItemId)
            .Take(50)
            .ToListAsync();

        var recs = new List<Recommendation>();

        // Compute baseline price and margin
        var baseCalc = await _engine.CalculateLinePrice(customerId, itemId, quantity, unitId, currencyCode, date);
        var baseUnit = baseCalc.FinalPrice;
        var baseMargin = baseUnit - item.CostPrice;

        foreach (var c in candidates)
        {
            var price = await _engine.CalculateLinePrice(customerId, c.ItemId, quantity, unitId, currencyCode, date);
            var unit = price.FinalPrice;
            var margin = unit - c.CostPrice;

            if (c.ItemId == item.ItemId) continue;

            // Simple rules: substitute with higher margin but similar price; cheaper alternative; upsell with small delta but better margin
            if (unit <= baseUnit * 0.98m)
            {
                recs.Add(new Recommendation
                {
                    ItemId = c.ItemId,
                    ItemName = c.ItemName,
                    UnitPrice = unit,
                    Type = "cheaper",
                    Reason = $"{unit:N2} {currencyCode} ist günstiger als {baseUnit:N2}"
                });
            }
            else if (margin > baseMargin * 1.10m && unit <= baseUnit * 1.03m)
            {
                recs.Add(new Recommendation
                {
                    ItemId = c.ItemId,
                    ItemName = c.ItemName,
                    UnitPrice = unit,
                    Type = "higher-margin",
                    Reason = $"Höhere Marge bei ähnlichem Preis (Δ≈{(unit - baseUnit):N2})"
                });
            }
            else if (unit <= baseUnit * 1.05m && margin > baseMargin)
            {
                recs.Add(new Recommendation
                {
                    ItemId = c.ItemId,
                    ItemName = c.ItemName,
                    UnitPrice = unit,
                    Type = "upsell",
                    Reason = $"Upsell: leicht teurer, bessere Marge"
                });
            }
        }

        return recs
            .OrderBy(r => r.Type)
            .ThenBy(r => r.UnitPrice)
            .Take(5)
            .ToList();
    }
}

public class Recommendation
{
    public string ItemId { get; set; } = "";
    public string ItemName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public string Type { get; set; } = ""; // cheaper | higher-margin | upsell
    public string Reason { get; set; } = "";
}


