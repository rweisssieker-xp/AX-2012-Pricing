using Microsoft.Extensions.Configuration;
using OrderManagement.API.Models;

namespace OrderManagement.API.Services;

public class CampaignService
{
    private readonly IConfiguration _config;
    public CampaignService(IConfiguration config) { _config = config; }

    public CampaignMatch? GetApplicableCampaign(string customerId, string? customerGroupId, string itemId, string? itemGroupId, string currencyCode, DateTime date)
    {
        var rules = _config.GetSection("Campaigns").Get<List<CampaignRule>>() ?? new();
        CampaignRule? best = null;
        foreach (var r in rules)
        {
            if (!IsDateInRange(r.fromDate, r.toDate, date)) continue;
            if (IsInBlackout(r.blackouts, date)) continue;
            if (!ScopeMatches(r.accountCode, r.accountRelation, customerId, customerGroupId)) continue;
            if (!ScopeMatches(r.itemCode, r.itemRelation, itemId, itemGroupId)) continue;
            if (best == null || r.priority > best.priority) best = r;
        }
        if (best == null) return null;
        return new CampaignMatch { Name = best.name ?? "Campaign", Percent = best.percent ?? 0m };
    }

    private static bool IsDateInRange(DateTime from, DateTime? to, DateTime d)
        => d >= from && (to == null || d <= to.Value);

    private static bool IsInBlackout(List<BlackoutRange>? ranges, DateTime d)
        => (ranges ?? new()).Any(b => IsDateInRange(b.from, b.to, d));

    private static bool ScopeMatches(string code, string? rel, string tableId, string? groupId)
    {
        return code switch
        {
            "All" => true,
            "Table" => string.Equals(rel, tableId, StringComparison.OrdinalIgnoreCase),
            "Group" => string.Equals(rel, groupId, StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }
}

public class CampaignMatch
{
    public string Name { get; set; } = "";
    public decimal Percent { get; set; }
}

public class CampaignRule
{
    public string? name { get; set; }
    public DateTime fromDate { get; set; }
    public DateTime? toDate { get; set; }
    public int priority { get; set; }
    public string accountCode { get; set; } = "All"; // All/Table/Group
    public string? accountRelation { get; set; }
    public string itemCode { get; set; } = "All"; // All/Table/Group
    public string? itemRelation { get; set; }
    public decimal? percent { get; set; }
    public List<BlackoutRange>? blackouts { get; set; }
}

public class BlackoutRange
{
    public DateTime from { get; set; }
    public DateTime? to { get; set; }
}


