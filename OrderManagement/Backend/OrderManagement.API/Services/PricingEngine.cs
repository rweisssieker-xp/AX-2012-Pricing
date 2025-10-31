using OrderManagement.API.Models;
using OrderManagement.API.Data;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.API.Services;

/// <summary>
/// AX 2012 R3 CU13 Compatible Pricing Engine
/// Implements complete trade agreement logic (Handelsvereinbarungen)
/// </summary>
public class PricingEngine
{
    private readonly OrderManagementDbContext _context;

    public PricingEngine(OrderManagementDbContext context)
    {
        _context = context;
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

        // Get base price from item master
        result.BasePrice = item.SalesPrice;
        steps.Add($"Base Price from Item Master: {result.BasePrice:N2} {currencyCode}");

        // 1. PRICE CALCULATION (RelationType = 0)
        // Search hierarchy for best price
        var price = await FindBestPrice(
            customer.CustomerId,
            customer.CustomerGroupId,
            item.ItemId,
            item.ItemGroupId,
            quantity,
            unitId,
            currencyCode,
            orderDate);

        if (price != null)
        {
            result.BasePrice = price.Value;
            result.AppliedPriceAgreementId = $"TA-{price.AgreementId}";
            steps.Add($"Applied Trade Agreement Price: {price.Value:N2} {currencyCode} " +
                     $"[{price.AccountScope}/{price.ItemScope}, Qty >= {price.FromQty}]");
        }

        result.FinalPrice = result.BasePrice;

        // 2. LINE DISCOUNT CALCULATION (RelationType = 1)
        var lineDiscount = await FindBestLineDiscount(
            customer.CustomerId,
            customer.CustomerGroupId,
            item.ItemId,
            item.ItemGroupId,
            quantity,
            unitId,
            currencyCode,
            orderDate);

        if (lineDiscount != null)
        {
            if (lineDiscount.DiscountPercent > 0)
            {
                result.LineDiscountPercent = lineDiscount.DiscountPercent;
                result.LineDiscountAmount = result.FinalPrice * quantity * (lineDiscount.DiscountPercent / 100);
                result.FinalPrice = result.FinalPrice * (1 - lineDiscount.DiscountPercent / 100);

                steps.Add($"Applied Line Discount: {lineDiscount.DiscountPercent:N2}% " +
                         $"[{lineDiscount.AccountScope}/{lineDiscount.ItemScope}]");
            }

            if (lineDiscount.DiscountAmount > 0)
            {
                result.LineDiscountAmount += lineDiscount.DiscountAmount;
                result.FinalPrice -= (lineDiscount.DiscountAmount / quantity);

                steps.Add($"Applied Line Discount Amount: {lineDiscount.DiscountAmount:N2} {currencyCode}");
            }

            result.AppliedLineDiscAgreementId = $"TA-{lineDiscount.AgreementId}";
        }

        result.CalculationSteps = steps;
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

        if (multiLineDiscount?.DiscountPercent1 != null && multiLineDiscount.DiscountPercent1 > 0)
        {
            result.MultiLineDiscountPercent = multiLineDiscount.DiscountPercent1.Value;
            result.MultiLineDiscountAmount = subtotal * (result.MultiLineDiscountPercent / 100);
            result.AppliedDiscounts.Add($"Multi-Line Discount: {result.MultiLineDiscountPercent:N2}% (Lines >= {multiLineDiscount.FromQty})");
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

        if (endDiscount?.DiscountPercent1 != null && endDiscount.DiscountPercent1 > 0)
        {
            result.EndDiscountPercent = endDiscount.DiscountPercent1.Value;
            result.EndDiscountAmount = orderTotal * (result.EndDiscountPercent / 100);
            result.AppliedDiscounts.Add($"End Discount: {result.EndDiscountPercent:N2}% (Order Total >= {endDiscount.FromQty:N2})");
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
                return new PriceAgreementResult
                {
                    AgreementId = agreement.TradeAgreementId,
                    Value = agreement.Amount!.Value,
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
                (agreement.DiscountPercent1 > 0 || agreement.Amount > 0))
            {
                return new DiscountAgreementResult
                {
                    AgreementId = agreement.TradeAgreementId,
                    DiscountPercent = agreement.DiscountPercent1 ?? 0,
                    DiscountAmount = agreement.Amount ?? 0,
                    FromQty = agreement.FromQty,
                    AccountScope = combo.AccCode.ToString(),
                    ItemScope = combo.ItmCode.ToString()
                };
            }
        }

        return null;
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
