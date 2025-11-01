using OrderManagement.API.Models;
using OrderManagement.API.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OrderManagement.API.Cache;

namespace OrderManagement.API.Services;

/// <summary>
/// AX 2012 R3 CU13 Compatible Pricing Engine
/// Implements complete trade agreement logic (Handelsvereinbarungen)
/// </summary>
public class PricingEngine
{
    private readonly OrderManagementDbContext _context;
    private readonly IConfiguration _config;
    private readonly ICache _cache;

    public PricingEngine(OrderManagementDbContext context, IConfiguration config, ICache cache)
    {
        _context = context;
        _config = config;
        _cache = cache;
    }

    /// <summary>
    /// Calculate price for a sales line using AX 2012 trade agreement logic
    /// Search hierarchy: Table/Table → Table/Group → Group/Table → Group/Group → All/All
    /// </summary>
    public async Task<PriceCalculationResult> CalculateLinePrice(
        string customerId,
        string itemId,
        decimal quantity,
        string unitId,
        string currencyCode,
        DateTime orderDate)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var result = new PriceCalculationResult();
        var steps = new List<string>();

        // Get customer and item details
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        var item = await _context.Items
            .FirstOrDefaultAsync(i => i.ItemId == itemId);

        if (customer == null || item == null)
        {
            throw new Exception($"Customer {customerId} or Item {itemId} not found");
        }

        steps.Add($"Customer: {customer.CustomerName} (Group: {customer.CustomerGroupId})");
        steps.Add($"Item: {item.ItemName} (Group: {item.ItemGroupId})");
        steps.Add($"Quantity: {quantity} {unitId}, Date: {orderDate:yyyy-MM-dd}");

        // Normalize units for search and quantity
        var itemUnit = item.SalesUnitId ?? unitId;
        var normalizedQty = NormalizeQuantity(quantity, unitId, itemUnit, steps);

        // Price from customer pricelist (if any), else item master
        var priceList = new PriceListService(_config).GetPrice(customer.CustomerId, customer.CustomerGroupId, item.ItemId, itemUnit, currencyCode, orderDate);
        if (priceList != null)
        {
            result.BasePrice = priceList.Price;
            steps.Add($"Base Price from PriceList '{priceList.ListName}' v{priceList.Version}: {result.BasePrice:N4} {currencyCode}");
        }
        else
        {
            result.BasePrice = ConvertCurrency(item.SalesPrice, "EUR", currencyCode, steps);
            steps.Add($"Base Price from Item Master: {result.BasePrice:N4} {currencyCode}");
        }

        // 1. PRICE CALCULATION (RelationType = 0)
        // Search hierarchy for best price
        var price = await FindBestPrice(
            customer.CustomerId,
            customer.CustomerGroupId,
            item.ItemId,
            item.ItemGroupId,
            normalizedQty,
            itemUnit,
            currencyCode,
            orderDate);

        if (price != null)
        {
            result.BasePrice = price.Value;
            result.AppliedPriceAgreementId = $"TA-{price.AgreementId}";
            steps.Add($"Applied Trade Agreement Price: {price.Value:N4} {currencyCode} " +
                     $"[{price.AccountScope}/{price.ItemScope}, Qty >= {price.FromQty}]");
        }

        result.FinalPrice = result.BasePrice;

        // 2. LINE DISCOUNT CALCULATION (RelationType = 1)
        var lineDiscount = await FindBestLineDiscount(
            customer.CustomerId,
            customer.CustomerGroupId,
            item.ItemId,
            item.ItemGroupId,
            normalizedQty,
            itemUnit,
            currencyCode,
            orderDate);

        if (lineDiscount != null)
        {
            var combine = (_config["PricingRules:LineDiscountCombination"] ?? "multiplicative").ToLowerInvariant();
            var maxPercent = _config.GetValue<decimal?>("PricingRules:MaxLineDiscountPercent") ?? 100m;
            var appliedPercent = 0m;

            if (lineDiscount.DiscountPercent > 0)
            {
                result.LineDiscountPercent = lineDiscount.DiscountPercent;
                appliedPercent = Math.Min(lineDiscount.DiscountPercent, maxPercent);
                if (combine == "multiplicative")
                {
                    var before = result.FinalPrice;
                    result.FinalPrice = RoundPrice(result.FinalPrice * (1 - appliedPercent / 100));
                    result.LineDiscountAmount = RoundAmount((before - result.FinalPrice) * normalizedQty);
                }

                steps.Add($"Applied Line Discount: {lineDiscount.DiscountPercent:N2}% " +
                         $"[{lineDiscount.AccountScope}/{lineDiscount.ItemScope}]");
            }

            if (lineDiscount.DiscountAmount > 0)
            {
                result.LineDiscountAmount += RoundAmount(lineDiscount.DiscountAmount);
                var perUnit = normalizedQty > 0 ? (lineDiscount.DiscountAmount / normalizedQty) : lineDiscount.DiscountAmount;
                if (combine == "additive" && appliedPercent > 0)
                {
                    // Apply percent on original, then subtract fixed amount on top
                    var before = result.FinalPrice;
                    var afterPercent = RoundPrice(before * (1 - appliedPercent / 100));
                    result.LineDiscountAmount = RoundAmount(result.LineDiscountAmount + (before - afterPercent) * normalizedQty);
                    result.FinalPrice = RoundPrice(afterPercent - perUnit);
                }
                else
                {
                    result.FinalPrice = RoundPrice(result.FinalPrice - perUnit);
                }

                steps.Add($"Applied Line Discount Amount: {lineDiscount.DiscountAmount:N2} {currencyCode}");
            }

            result.AppliedLineDiscAgreementId = $"TA-{lineDiscount.AgreementId}";
        }

        // 3. CAMPAIGN DISCOUNT (seasonal/campaigns)
        var campaignService = new CampaignService(_config);
        var campaign = campaignService.GetApplicableCampaign(customer.CustomerId, customer.CustomerGroupId, item.ItemId, item.ItemGroupId, currencyCode, orderDate);
        if (campaign != null && campaign.Percent > 0)
        {
            var before = result.FinalPrice;
            result.FinalPrice = RoundPrice(result.FinalPrice * (1 - campaign.Percent / 100m));
            result.LineDiscountAmount += RoundAmount((before - result.FinalPrice) * normalizedQty);
            result.CalculationSteps.Add($"Applied Campaign '{campaign.Name}': {campaign.Percent:N2}%");
        }

        // 4. Cost-based guardrails
        var enforce = _config.GetValue<bool>("CostPricing:Enforce");
        if (enforce)
        {
            var markup = _config.GetValue<decimal?>("CostPricing:DefaultMarkupPercent") ?? 0m;
            var minMargin = _config.GetValue<decimal?>("CostPricing:MinMarginPercent") ?? 0m;
            var cost = item.CostPrice;
            var minByMarkup = cost * (1 + markup / 100m);
            var minByMargin = minMargin >= 100m ? minByMarkup : (minMargin <= 0 ? 0m : cost / (1 - (minMargin / 100m)));
            var minAllowed = Math.Max(minByMarkup, minByMargin);
            if (result.FinalPrice < minAllowed)
            {
                steps.Add($"Raised to cost guardrail: {minAllowed:N4} (cost {cost:N4}, markup {markup:N2}%, min margin {minMargin:N2}%)");
                result.FinalPrice = minAllowed;
            }
        }

        // 5. Market-specific rounding
        result.FinalPrice = ApplyMarketRounding(result.FinalPrice, currencyCode, steps);
        result.BasePrice = RoundPrice(result.BasePrice);
        result.LineDiscountAmount = RoundAmount(result.LineDiscountAmount);
        result.CalculationSteps = steps;

        // 6. Persist trace (fire-and-forget best effort)
        try
        {
            var trace = new PricingTraceService().BuildTrace(result);
            // fallback context: item/customer; in real call, pass order/line id
            await new TraceAuditService(_context).SaveLineTraceAsync($"{customerId}:{itemId}:{orderDate:yyyyMMdd}", trace);
        }
        catch { /* ignore */ }

        sw.Stop();
        var maxMs = _config.GetValue<int?>("SLA:PricingMaxMs") ?? 0;
        if (maxMs > 0 && sw.ElapsedMilliseconds > maxMs)
        {
            Serilog.Log.Warning("Pricing SLA exceeded: {Elapsed}ms > {Max}ms for Customer={Customer} Item={Item}", sw.ElapsedMilliseconds, maxMs, customerId, itemId);
        }
        return result;
    }

    /// <summary>
    /// Calculate multi-line and end discounts for entire order
    /// </summary>
    public async Task<OrderDiscountResult> CalculateOrderDiscounts(
        string customerId,
        List<SalesOrderLineCalculation> lines,
        string currencyCode,
        DateTime orderDate)
    {
        var result = new OrderDiscountResult();

        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        if (customer == null)
            return result;

        var subtotal = lines.Sum(l => l.Quantity * l.UnitPrice);
        var lineCount = lines.Count;

        // 1. MULTI-LINE DISCOUNT (RelationType = 2)
        // Based on number of lines in order
        var multiLineDiscount = await _context.TradeAgreements
            .Where(ta => ta.RelationType == RelationType.MultiLineDiscSales)
            .Where(ta => ta.FromDate <= orderDate && (ta.ToDate == null || ta.ToDate >= orderDate))
            .Where(ta => ta.CurrencyCode == currencyCode || ta.CurrencyCode == "EUR")
            .Where(ta => lineCount >= ta.FromQty)
            .Where(ta =>
                // Account matching
                (ta.AccountCode == AccountCode.Table && ta.AccountRelation == customerId) ||
                (ta.AccountCode == AccountCode.Group && ta.AccountRelation == customer.CustomerGroupId) ||
                (ta.AccountCode == AccountCode.All)
            )
            .OrderByDescending(ta => ta.AccountCode)  // Table > Group > All
            .ThenByDescending(ta => ta.FromQty)       // Higher quantity first
            .FirstOrDefaultAsync();

        if (multiLineDiscount != null)
        {
            if (multiLineDiscount.DiscountPercent1 is > 0)
            {
                result.MultiLineDiscountPercent = multiLineDiscount.DiscountPercent1.Value;
                result.MultiLineDiscountAmount += RoundAmount(subtotal * (result.MultiLineDiscountPercent / 100));
            }
            if (multiLineDiscount.DiscountPercent2 is > 0)
            {
                result.MultiLineDiscountAmount += RoundAmount((subtotal - result.MultiLineDiscountAmount) * (multiLineDiscount.DiscountPercent2.Value / 100));
            }
            if (multiLineDiscount.Amount is > 0)
            {
                result.MultiLineDiscountAmount += RoundAmount(multiLineDiscount.Amount.Value);
            }
            result.AppliedDiscounts.Add($"Multi-Line Discount applied (Lines >= {multiLineDiscount.FromQty})");
        }

        // 2. END DISCOUNT (RelationType = 3)
        // Based on total order value
        var orderTotal = subtotal - result.MultiLineDiscountAmount;

        var endDiscount = await _context.TradeAgreements
            .Where(ta => ta.RelationType == RelationType.EndDiscSales)
            .Where(ta => ta.FromDate <= orderDate && (ta.ToDate == null || ta.ToDate >= orderDate))
            .Where(ta => ta.CurrencyCode == currencyCode || ta.CurrencyCode == "EUR")
            .Where(ta => orderTotal >= ta.FromQty) // FromQty is used as minimum order value
            .Where(ta =>
                (ta.AccountCode == AccountCode.Table && ta.AccountRelation == customerId) ||
                (ta.AccountCode == AccountCode.Group && ta.AccountRelation == customer.CustomerGroupId) ||
                (ta.AccountCode == AccountCode.All)
            )
            .OrderByDescending(ta => ta.AccountCode)
            .ThenByDescending(ta => ta.FromQty)
            .FirstOrDefaultAsync();

        if (endDiscount != null)
        {
            if (endDiscount.DiscountPercent1 is > 0)
            {
                result.EndDiscountPercent = endDiscount.DiscountPercent1.Value;
                result.EndDiscountAmount += RoundAmount(orderTotal * (result.EndDiscountPercent / 100));
            }
            if (endDiscount.DiscountPercent2 is > 0)
            {
                result.EndDiscountAmount += RoundAmount((orderTotal - result.EndDiscountAmount) * (endDiscount.DiscountPercent2.Value / 100));
            }
            if (endDiscount.Amount is > 0)
            {
                result.EndDiscountAmount += RoundAmount(endDiscount.Amount.Value);
            }
            result.AppliedDiscounts.Add($"End Discount applied (Order Total >= {endDiscount.FromQty:N2})");
        }

        return result;
    }

    /// <summary>
    /// Find best price following AX 2012 search hierarchy
    /// Priority: Table/Table > Table/Group > Table/All > Group/Table > Group/Group > Group/All > All/Table > All/Group > All/All
    /// Within same priority: Highest quantity bracket wins
    /// </summary>
    private async Task<PriceAgreementResult?> FindBestPrice(
        string customerId,
        string? customerGroupId,
        string itemId,
        string? itemGroupId,
        decimal quantity,
        string unitId,
        string currencyCode,
        DateTime orderDate)
    {
        // Define search order (AX 2012 hierarchy)
        var searchCombinations = new[]
        {
            new { AccCode = AccountCode.Table, AccRel = customerId, ItmCode = ItemCode.Table, ItmRel = itemId, Priority = 1 },
            new { AccCode = AccountCode.Table, AccRel = customerId, ItmCode = ItemCode.Group, ItmRel = itemGroupId, Priority = 2 },
            new { AccCode = AccountCode.Table, AccRel = customerId, ItmCode = ItemCode.All, ItmRel = (string?)null, Priority = 3 },
            new { AccCode = AccountCode.Group, AccRel = customerGroupId, ItmCode = ItemCode.Table, ItmRel = itemId, Priority = 4 },
            new { AccCode = AccountCode.Group, AccRel = customerGroupId, ItmCode = ItemCode.Group, ItmRel = itemGroupId, Priority = 5 },
            new { AccCode = AccountCode.Group, AccRel = customerGroupId, ItmCode = ItemCode.All, ItmRel = (string?)null, Priority = 6 },
            new { AccCode = AccountCode.All, AccRel = (string?)null, ItmCode = ItemCode.Table, ItmRel = itemId, Priority = 7 },
            new { AccCode = AccountCode.All, AccRel = (string?)null, ItmCode = ItemCode.Group, ItmRel = itemGroupId, Priority = 8 },
            new { AccCode = AccountCode.All, AccRel = (string?)null, ItmCode = ItemCode.All, ItmRel = (string?)null, Priority = 9 },
        };

        foreach (var combo in searchCombinations.Where(c => c.AccRel != null || c.AccCode == AccountCode.All))
        {
            var cacheKey = $"price:{combo.AccCode}:{combo.AccRel}:{combo.ItmCode}:{combo.ItmRel}:{unitId}:{currencyCode}:{orderDate:yyyyMMdd}:{quantity}";
            var cached = _cache.Get<TradeAgreement>(cacheKey);
            if (cached != null)
            {
                var valueCached = cached.Amount!.Value;
                if (!string.IsNullOrEmpty(cached.UnitId) && cached.UnitId != unitId)
                {
                    var factorC = GetUnitFactor(cached.UnitId!, unitId);
                    valueCached = factorC == 0 ? valueCached : valueCached / factorC;
                }
                if (!string.Equals(cached.CurrencyCode, currencyCode, StringComparison.OrdinalIgnoreCase))
                {
                    valueCached = ConvertCurrency(valueCached, cached.CurrencyCode, currencyCode, null);
                }
                return new PriceAgreementResult
                {
                    AgreementId = cached.TradeAgreementId,
                    Value = RoundPrice(valueCached),
                    FromQty = cached.FromQty,
                    AccountScope = combo.AccCode.ToString(),
                    ItemScope = combo.ItmCode.ToString()
                };
            }

            var query = _context.TradeAgreements
                .Where(ta => ta.RelationType == RelationType.PriceSales)
                .Where(ta => ta.AccountCode == combo.AccCode)
                .Where(ta => ta.ItemCode == combo.ItmCode)
                .Where(ta => ta.FromDate <= orderDate && (ta.ToDate == null || ta.ToDate >= orderDate))
                .Where(ta => ta.CurrencyCode == currencyCode || ta.CurrencyCode == "EUR")
                .Where(ta => quantity >= ta.FromQty)
                .Where(ta => ta.ToQty == null || quantity <= ta.ToQty)
                .Where(ta => ta.Amount != null && ta.Amount > 0);

            // Add relation filters
            if (combo.AccCode != AccountCode.All)
                query = query.Where(ta => ta.AccountRelation == combo.AccRel);

            if (combo.ItmCode != ItemCode.All && combo.ItmRel != null)
                query = query.Where(ta => ta.ItemRelation == combo.ItmRel);

            // Add unit filter if specified
            if (!string.IsNullOrEmpty(unitId))
                query = query.Where(ta => ta.UnitId == null || ta.UnitId == unitId);

            var agreement = await query
                .OrderByDescending(ta => ta.FromQty) // Prefer higher quantity brackets
                .FirstOrDefaultAsync();

            if (agreement != null)
            {
                _cache.Set(cacheKey, agreement, TimeSpan.FromMinutes(5));
                var value = agreement.Amount!.Value;
                if (!string.IsNullOrEmpty(agreement.UnitId) && agreement.UnitId != unitId)
                {
                    var factor = GetUnitFactor(agreement.UnitId!, unitId);
                    value = factor == 0 ? value : value / factor;
                }
                if (!string.Equals(agreement.CurrencyCode, currencyCode, StringComparison.OrdinalIgnoreCase))
                {
                    value = ConvertCurrency(value, agreement.CurrencyCode, currencyCode, null);
                }
                return new PriceAgreementResult
                {
                    AgreementId = agreement.TradeAgreementId,
                    Value = RoundPrice(value),
                    FromQty = agreement.FromQty,
                    AccountScope = combo.AccCode.ToString(),
                    ItemScope = combo.ItmCode.ToString()
                };
            }
        }

        return null;
    }

    /// <summary>
    /// Find best line discount following AX 2012 search hierarchy
    /// </summary>
    private async Task<DiscountAgreementResult?> FindBestLineDiscount(
        string customerId,
        string? customerGroupId,
        string itemId,
        string? itemGroupId,
        decimal quantity,
        string unitId,
        string currencyCode,
        DateTime orderDate)
    {
        var searchCombinations = new[]
        {
            new { AccCode = AccountCode.Table, AccRel = customerId, ItmCode = ItemCode.Table, ItmRel = itemId },
            new { AccCode = AccountCode.Table, AccRel = customerId, ItmCode = ItemCode.Group, ItmRel = itemGroupId },
            new { AccCode = AccountCode.Table, AccRel = customerId, ItmCode = ItemCode.All, ItmRel = (string?)null },
            new { AccCode = AccountCode.Group, AccRel = customerGroupId, ItmCode = ItemCode.Table, ItmRel = itemId },
            new { AccCode = AccountCode.Group, AccRel = customerGroupId, ItmCode = ItemCode.Group, ItmRel = itemGroupId },
            new { AccCode = AccountCode.Group, AccRel = customerGroupId, ItmCode = ItemCode.All, ItmRel = (string?)null },
            new { AccCode = AccountCode.All, AccRel = (string?)null, ItmCode = ItemCode.Table, ItmRel = itemId },
            new { AccCode = AccountCode.All, AccRel = (string?)null, ItmCode = ItemCode.Group, ItmRel = itemGroupId },
            new { AccCode = AccountCode.All, AccRel = (string?)null, ItmCode = ItemCode.All, ItmRel = (string?)null },
        };

        foreach (var combo in searchCombinations.Where(c => c.AccRel != null || c.AccCode == AccountCode.All))
        {
            var query = _context.TradeAgreements
                .Where(ta => ta.RelationType == RelationType.LineDiscSales)
                .Where(ta => ta.AccountCode == combo.AccCode)
                .Where(ta => ta.ItemCode == combo.ItmCode)
                .Where(ta => ta.FromDate <= orderDate && (ta.ToDate == null || ta.ToDate >= orderDate))
                .Where(ta => ta.CurrencyCode == currencyCode || ta.CurrencyCode == "EUR")
                .Where(ta => quantity >= ta.FromQty)
                .Where(ta => ta.ToQty == null || quantity <= ta.ToQty);

            if (combo.AccCode != AccountCode.All)
                query = query.Where(ta => ta.AccountRelation == combo.AccRel);

            if (combo.ItmCode != ItemCode.All && combo.ItmRel != null)
                query = query.Where(ta => ta.ItemRelation == combo.ItmRel);

            if (!string.IsNullOrEmpty(unitId))
                query = query.Where(ta => ta.UnitId == null || ta.UnitId == unitId);

            var agreement = await query
                .OrderByDescending(ta => ta.FromQty)
                .FirstOrDefaultAsync();

            if (agreement != null &&
                ((agreement.DiscountPercent1 ?? 0) > 0 || (agreement.DiscountPercent2 ?? 0) > 0 || (agreement.Amount ?? 0) > 0))
            {
                var totalPercent = (agreement.DiscountPercent1 ?? 0) + (agreement.DiscountPercent2 ?? 0);
                var amount = agreement.Amount ?? 0m;
                if (agreement.SearchAgain)
                {
                    var next = await query.Where(ta => ta.TradeAgreementId != agreement.TradeAgreementId)
                        .OrderByDescending(ta => ta.FromQty)
                        .FirstOrDefaultAsync();
                    if (next != null)
                    {
                        totalPercent += (next.DiscountPercent1 ?? 0) + (next.DiscountPercent2 ?? 0);
                        amount += next.Amount ?? 0;
                    }
                }

                return new DiscountAgreementResult
                {
                    AgreementId = agreement.TradeAgreementId,
                    DiscountPercent = totalPercent,
                    DiscountAmount = amount,
                    FromQty = agreement.FromQty,
                    AccountScope = combo.AccCode.ToString(),
                    ItemScope = combo.ItmCode.ToString()
                };
            }
        }

        return null;
    }
    private decimal NormalizeQuantity(decimal quantity, string fromUnit, string toUnit, List<string> steps)
    {
        if (string.Equals(fromUnit, toUnit, StringComparison.OrdinalIgnoreCase)) return quantity;
        var factor = GetUnitFactor(fromUnit, toUnit);
        if (factor == 0) return quantity;
        var converted = quantity * factor;
        steps.Add($"Converted {quantity} {fromUnit} -> {converted} {toUnit}");
        return converted;
    }

    private decimal GetUnitFactor(string from, string to)
    {
        if (string.Equals(from, to, StringComparison.OrdinalIgnoreCase)) return 1m;
        var conversions = _config.GetSection("UnitConversions").Get<UnitConversionEntry[]>() ?? Array.Empty<UnitConversionEntry>();
        var entry = conversions.FirstOrDefault(c => string.Equals(c.from, from, StringComparison.OrdinalIgnoreCase) && string.Equals(c.to, to, StringComparison.OrdinalIgnoreCase));
        return entry?.factor ?? 0m;
    }

    private decimal ConvertCurrency(decimal amount, string from, string to, List<string>? steps)
    {
        if (string.Equals(from, to, StringComparison.OrdinalIgnoreCase)) return amount;
        var rates = _config.GetSection("ExchangeRates:Rates");
        var fromRate = rates.GetValue<decimal?>(from.ToUpper()) ?? 1m;
        var toRate = rates.GetValue<decimal?>(to.ToUpper()) ?? 1m;
        var eurAmount = amount / fromRate;
        var converted = eurAmount * toRate;
        steps?.Add($"Currency {from}->{to}: {amount:N4} -> {converted:N4}");
        return converted;
    }

    private static decimal RoundPrice(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);
    private static decimal RoundAmount(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private decimal ApplyMarketRounding(decimal value, string currencyCode, List<string> steps)
    {
        var section = _config.GetSection($"MarketRounding:Currencies:{currencyCode.ToUpper()}");
        var decimals = section.GetValue<int?>("decimals") ?? 2;
        var psychological = section.GetValue<bool?>("psychological") ?? false;
        var rounded = Math.Round(value, decimals, MidpointRounding.AwayFromZero);
        if (psychological && decimals >= 2)
        {
            // Set last two decimals to .99 style
            var floor = Math.Truncate(rounded * 100m) / 100m;
            rounded = floor + 0.99m;
        }
        steps.Add($"Market rounding {currencyCode}: {value:N4} -> {rounded:N2}");
        return rounded;
    }
}

// Helper classes
public class PriceAgreementResult
{
    public int AgreementId { get; set; }
    public decimal Value { get; set; }
    public decimal FromQty { get; set; }
    public string AccountScope { get; set; } = "";
    public string ItemScope { get; set; } = "";
}

public class DiscountAgreementResult
{
    public int AgreementId { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FromQty { get; set; }
    public string AccountScope { get; set; } = "";
    public string ItemScope { get; set; } = "";
}

public class SalesOrderLineCalculation
{
    public string ItemId { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string UnitId { get; set; } = "";
}

public class UnitConversionEntry
{
    public string from { get; set; } = "";
    public string to { get; set; } = "";
    public decimal factor { get; set; }
}

public partial class PricingEngine
{
    public async Task<List<NextBreakSuggestion>> GetNextQuantityBreaks(
        string customerId,
        string itemId,
        decimal quantity,
        string unitId,
        string currencyCode,
        DateTime orderDate,
        int maxSuggestions = 3)
    {
        var item = await _context.Items.FirstOrDefaultAsync(i => i.ItemId == itemId) ?? throw new Exception("Item not found");
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == customerId) ?? throw new Exception("Customer not found");

        var itemUnit = item.SalesUnitId ?? unitId;
        var normalizedQty = NormalizeQuantity(quantity, unitId, itemUnit, new List<string>());

        var searchCombinations = new[]
        {
            new { AccCode = AccountCode.Table, AccRel = customerId, ItmCode = ItemCode.Table, ItmRel = itemId },
            new { AccCode = AccountCode.Table, AccRel = customerId, ItmCode = ItemCode.Group, ItmRel = item.ItemGroupId },
            new { AccCode = AccountCode.Table, AccRel = customerId, ItmCode = ItemCode.All, ItmRel = (string?)null },
            new { AccCode = AccountCode.Group, AccRel = customer.CustomerGroupId, ItmCode = ItemCode.Table, ItmRel = itemId },
            new { AccCode = AccountCode.Group, AccRel = customer.CustomerGroupId, ItmCode = ItemCode.Group, ItmRel = item.ItemGroupId },
            new { AccCode = AccountCode.Group, AccRel = customer.CustomerGroupId, ItmCode = ItemCode.All, ItmRel = (string?)null },
            new { AccCode = AccountCode.All, AccRel = (string?)null, ItmCode = ItemCode.Table, ItmRel = itemId },
            new { AccCode = AccountCode.All, AccRel = (string?)null, ItmCode = ItemCode.Group, ItmRel = item.ItemGroupId },
            new { AccCode = AccountCode.All, AccRel = (string?)null, ItmCode = ItemCode.All, ItmRel = (string?)null },
        };

        var candidates = new List<NextBreakSuggestion>();

        foreach (var combo in searchCombinations.Where(c => c.AccRel != null || c.AccCode == AccountCode.All))
        {
            var q = _context.TradeAgreements
                .Where(ta => ta.RelationType == RelationType.PriceSales)
                .Where(ta => ta.AccountCode == combo.AccCode)
                .Where(ta => ta.ItemCode == combo.ItmCode)
                .Where(ta => ta.FromDate <= orderDate && (ta.ToDate == null || ta.ToDate >= orderDate))
                .Where(ta => ta.CurrencyCode == currencyCode || ta.CurrencyCode == "EUR")
                .Where(ta => normalizedQty < ta.FromQty)
                .Where(ta => ta.Amount != null && ta.Amount > 0);

            if (combo.AccCode != AccountCode.All)
                q = q.Where(ta => ta.AccountRelation == combo.AccRel);
            if (combo.ItmCode != ItemCode.All && combo.ItmRel != null)
                q = q.Where(ta => ta.ItemRelation == combo.ItmRel);
            if (!string.IsNullOrEmpty(itemUnit))
                q = q.Where(ta => ta.UnitId == null || ta.UnitId == itemUnit);

            var next = await q.OrderBy(ta => ta.FromQty).FirstOrDefaultAsync();
            if (next != null)
            {
                var value = next.Amount!.Value;
                if (!string.IsNullOrEmpty(next.UnitId) && next.UnitId != itemUnit)
                {
                    var f = GetUnitFactor(next.UnitId!, itemUnit);
                    value = f == 0 ? value : value / f;
                }
                if (!string.Equals(next.CurrencyCode, currencyCode, StringComparison.OrdinalIgnoreCase))
                {
                    value = ConvertCurrency(value, next.CurrencyCode, currencyCode, null);
                }

                candidates.Add(new NextBreakSuggestion
                {
                    FromQty = next.FromQty,
                    PricePerUnit = RoundPrice(value),
                    AgreementId = $"TA-{next.TradeAgreementId}"
                });
            }
        }

        var result = candidates
            .GroupBy(c => c.FromQty)
            .Select(g => g.OrderBy(c => c.PricePerUnit).First())
            .OrderBy(c => c.FromQty)
            .Take(maxSuggestions)
            .ToList();

        return result;
    }
}
