using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;

namespace OrderManagement.API.Services;

public class AgreementAnalysisService
{
    private readonly OrderManagementDbContext _db;
    public AgreementAnalysisService(OrderManagementDbContext db) { _db = db; }

    public async Task<List<AgreementConflict>> FindConflicts(RelationType? relationType = null)
    {
        var q = _db.TradeAgreements.AsNoTracking();
        if (relationType != null) q = q.Where(t => t.RelationType == relationType);

        var list = await q.ToListAsync();

        var conflicts = new List<AgreementConflict>();

        // Group by scope keys to reduce comparisons
        var groups = list.GroupBy(t => new
        {
            t.RelationType,
            t.AccountCode,
            AccountRel = t.AccountCode == AccountCode.All ? "__ALL__" : (t.AccountRelation ?? ""),
            t.ItemCode,
            ItemRel = t.ItemCode == ItemCode.All ? "__ALL__" : (t.ItemRelation ?? ""),
            Currency = t.CurrencyCode.ToUpperInvariant(),
            Unit = (t.UnitId ?? "__ANY__").ToUpperInvariant()
        });

        foreach (var g in groups)
        {
            var items = g.OrderBy(t => t.FromDate).ThenBy(t => t.FromQty).ToList();
            for (int i = 0; i < items.Count; i++)
            {
                for (int j = i + 1; j < items.Count; j++)
                {
                    var a = items[i];
                    var b = items[j];

                    if (!DateOverlaps(a.FromDate, a.ToDate, b.FromDate, b.ToDate)) continue;
                    if (!QtyOverlaps(a.FromQty, a.ToQty, b.FromQty, b.ToQty)) continue;

                    conflicts.Add(new AgreementConflict
                    {
                        RelationType = g.Key.RelationType,
                        AccountCode = g.Key.AccountCode,
                        AccountRelation = g.Key.AccountRel,
                        ItemCode = g.Key.ItemCode,
                        ItemRelation = g.Key.ItemRel,
                        CurrencyCode = g.Key.Currency,
                        UnitId = g.Key.Unit == "__ANY__" ? null : g.Key.Unit,
                        AgreementA = a.TradeAgreementId,
                        AgreementB = b.TradeAgreementId,
                        OverlapFromDate = Max(a.FromDate, b.FromDate),
                        OverlapToDate = Min(a.ToDate, b.ToDate),
                        OverlapFromQty = Math.Max(a.FromQty, b.FromQty),
                        OverlapToQty = Min(a.ToQty, b.ToQty),
                        Suggestion = SuggestResolution(a, b)
                    });
                }
            }
        }

        return conflicts;
    }

    private static bool DateOverlaps(DateTime aFrom, DateTime? aTo, DateTime bFrom, DateTime? bTo)
    {
        var aEnd = aTo ?? DateTime.MaxValue;
        var bEnd = bTo ?? DateTime.MaxValue;
        return aFrom <= bEnd && bFrom <= aEnd;
    }

    private static bool QtyOverlaps(decimal aFrom, decimal? aTo, decimal bFrom, decimal? bTo)
    {
        var aEnd = aTo ?? decimal.MaxValue;
        var bEnd = bTo ?? decimal.MaxValue;
        return aFrom <= bEnd && bFrom <= aEnd;
    }

    private static DateTime? Min(DateTime? a, DateTime? b)
    {
        if (a == null) return b;
        if (b == null) return a;
        return a <= b ? a : b;
    }

    private static decimal? Min(decimal? a, decimal? b)
    {
        if (a == null) return b;
        if (b == null) return a;
        return a <= b ? a : b;
    }

    private static DateTime Max(DateTime a, DateTime b) => a >= b ? a : b;

    private static string SuggestResolution(TradeAgreement a, TradeAgreement b)
    {
        // Simple heuristic suggestion
        if (a.FromDate == b.FromDate)
            return "Adjust one agreement's FromDate or set non-overlapping quantity ranges.";
        if (a.FromQty == b.FromQty)
            return "Increase FromQty of the less specific agreement to avoid overlap.";
        return "Review priority or split date/quantity ranges to remove overlap.";
    }
}

public class AgreementConflict
{
    public RelationType RelationType { get; set; }
    public AccountCode AccountCode { get; set; }
    public string AccountRelation { get; set; } = "";
    public ItemCode ItemCode { get; set; }
    public string ItemRelation { get; set; } = "";
    public string CurrencyCode { get; set; } = "";
    public string? UnitId { get; set; }
    public int AgreementA { get; set; }
    public int AgreementB { get; set; }
    public DateTime OverlapFromDate { get; set; }
    public DateTime? OverlapToDate { get; set; }
    public decimal OverlapFromQty { get; set; }
    public decimal? OverlapToQty { get; set; }
    public string Suggestion { get; set; } = "";
}


