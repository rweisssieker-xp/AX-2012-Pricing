using Microsoft.Extensions.Configuration;

namespace OrderManagement.API.Services;

public class PriceListService
{
    private readonly IConfiguration _config;
    public PriceListService(IConfiguration config) { _config = config; }

    public PriceListMatch? GetPrice(string customerId, string? customerGroupId, string itemId, string unitId, string currencyCode, DateTime date)
    {
        var lists = _config.GetSection("PriceLists").Get<List<PriceList>>() ?? new();

        // Pick highest version, date-valid list by specificity: Table > Group > All
        var candidates = lists
            .Where(l => date >= l.fromDate && (l.toDate == null || date <= l.toDate))
            .Where(l => string.Equals(l.currencyCode, currencyCode, StringComparison.OrdinalIgnoreCase))
            .Select(l => new { l, spec = Specificity(l.customerCode, l.customerRelation, customerId, customerGroupId) })
            .Where(x => x.spec > 0)
            .OrderByDescending(x => x.spec).ThenByDescending(x => x.l.version)
            .Select(x => x.l);

        foreach (var list in candidates)
        {
            var item = list.items.FirstOrDefault(i => string.Equals(i.itemId, itemId, StringComparison.OrdinalIgnoreCase) && (i.unitId == null || string.Equals(i.unitId, unitId, StringComparison.OrdinalIgnoreCase)));
            if (item != null)
            {
                return new PriceListMatch { ListName = list.name ?? "PriceList", Version = list.version, Price = item.price, UnitId = item.unitId ?? unitId };
            }
        }
        return null;
    }

    private static int Specificity(string code, string? relation, string customerId, string? groupId)
    {
        if (code == "Table" && string.Equals(relation, customerId, StringComparison.OrdinalIgnoreCase)) return 3;
        if (code == "Group" && string.Equals(relation, groupId, StringComparison.OrdinalIgnoreCase)) return 2;
        if (code == "All") return 1;
        return 0;
    }
}

public class PriceList
{
    public string? name { get; set; }
    public int version { get; set; }
    public DateTime fromDate { get; set; }
    public DateTime? toDate { get; set; }
    public string customerCode { get; set; } = "All"; // All/Table/Group
    public string? customerRelation { get; set; }
    public string currencyCode { get; set; } = "EUR";
    public List<PriceListItem> items { get; set; } = new();
}

public class PriceListItem
{
    public string itemId { get; set; } = "";
    public string? unitId { get; set; }
    public decimal price { get; set; }
}

public class PriceListMatch
{
    public string ListName { get; set; } = "";
    public int Version { get; set; }
    public string UnitId { get; set; } = "";
    public decimal Price { get; set; }
}


