using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;
using System.Text;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgreementsController : ControllerBase
{
    private readonly OrderManagementDbContext _db;
    public AgreementsController(OrderManagementDbContext db) { _db = db; }

    [HttpGet("export")]
    public async Task<IActionResult> Export()
    {
        var list = await _db.TradeAgreements.AsNoTracking().OrderBy(t => t.TradeAgreementId).ToListAsync();
        var sb = new StringBuilder();
        sb.AppendLine("TradeAgreementId,RelationType,AccountCode,AccountRelation,ItemCode,ItemRelation,UnitId,FromQty,ToQty,Amount,DiscountPercent1,DiscountPercent2,CurrencyCode,FromDate,ToDate,SearchAgain");
        foreach (var t in list)
        {
            sb.AppendLine(string.Join(',', new string?[]
            {
                t.TradeAgreementId.ToString(),
                ((int)t.RelationType).ToString(),
                ((int)t.AccountCode).ToString(),
                Escape(t.AccountRelation),
                ((int)t.ItemCode).ToString(),
                Escape(t.ItemRelation),
                Escape(t.UnitId),
                t.FromQty.ToString(System.Globalization.CultureInfo.InvariantCulture),
                t.ToQty?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                t.Amount?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                t.DiscountPercent1?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                t.DiscountPercent2?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                Escape(t.CurrencyCode),
                t.FromDate.ToString("yyyy-MM-dd"),
                t.ToDate?.ToString("yyyy-MM-dd"),
                t.SearchAgain ? "1" : "0"
            }));
        }
        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", $"trade_agreements_{DateTime.Now:yyyyMMddHHmmss}.csv");
    }

    [HttpPost("import")]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<IActionResult> Import([FromForm] IFormFile file, [FromQuery] bool dryRun = true)
    {
        if (file == null || file.Length == 0) return BadRequest("No file uploaded");
        using var sr = new StreamReader(file.OpenReadStream(), Encoding.UTF8);
        string? header = await sr.ReadLineAsync();
        if (header == null) return BadRequest("Empty file");

        var toAdd = new List<TradeAgreement>();
        int lineNo = 1;
        while (!sr.EndOfStream)
        {
            var line = await sr.ReadLineAsync();
            lineNo++;
            if (string.IsNullOrWhiteSpace(line)) continue;
            var cols = SplitCsv(line);
            try
            {
                var ta = new TradeAgreement
                {
                    RelationType = (RelationType)int.Parse(cols[1]),
                    AccountCode = (AccountCode)int.Parse(cols[2]),
                    AccountRelation = NullIfEmpty(cols[3]),
                    ItemCode = (ItemCode)int.Parse(cols[4]),
                    ItemRelation = NullIfEmpty(cols[5]),
                    UnitId = NullIfEmpty(cols[6]),
                    FromQty = decimal.Parse(cols[7], System.Globalization.CultureInfo.InvariantCulture),
                    ToQty = ParseNullableDecimal(cols.ElementAtOrDefault(8)),
                    Amount = ParseNullableDecimal(cols.ElementAtOrDefault(9)),
                    DiscountPercent1 = ParseNullableDecimal(cols.ElementAtOrDefault(10)),
                    DiscountPercent2 = ParseNullableDecimal(cols.ElementAtOrDefault(11)),
                    CurrencyCode = NullIfEmpty(cols.ElementAtOrDefault(12)) ?? "EUR",
                    FromDate = DateTime.Parse(cols.ElementAtOrDefault(13) ?? DateTime.Today.ToString("yyyy-MM-dd")),
                    ToDate = ParseNullableDate(cols.ElementAtOrDefault(14)),
                    SearchAgain = (cols.ElementAtOrDefault(15) == "1")
                };
                toAdd.Add(ta);
            }
            catch (Exception ex)
            {
                return BadRequest($"Parse error at line {lineNo}: {ex.Message}");
            }
        }

        if (!dryRun)
        {
            await _db.TradeAgreements.AddRangeAsync(toAdd);
            await _db.SaveChangesAsync();
        }

        return Ok(new { count = toAdd.Count, dryRun });
    }

    private static string? NullIfEmpty(string? s) => string.IsNullOrWhiteSpace(s) ? null : s;
    private static decimal? ParseNullableDecimal(string? s) => string.IsNullOrWhiteSpace(s) ? null : decimal.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
    private static DateTime? ParseNullableDate(string? s) => string.IsNullOrWhiteSpace(s) ? null : DateTime.Parse(s);
    private static string Escape(string? v) => v == null ? "" : (v.Contains(',') || v.Contains('"')) ? $"\"{v.Replace("\"", "\"\"")}\"" : v;

    private static List<string> SplitCsv(string line)
    {
        var res = new List<string>();
        var sb = new StringBuilder();
        bool inQuotes = false;
        for (int i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                else inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                res.Add(sb.ToString()); sb.Clear();
            }
            else sb.Append(c);
        }
        res.Add(sb.ToString());
        return res;
    }
}


