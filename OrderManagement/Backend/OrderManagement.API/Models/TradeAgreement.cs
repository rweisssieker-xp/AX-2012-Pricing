namespace OrderManagement.API.Models;

/// <summary>
/// Trade Agreement Entity - AX 2012 R3 compatible
/// Represents pricing and discount agreements (Handelsvereinbarungen)
/// </summary>
public class TradeAgreement
{
    public int TradeAgreementId { get; set; }

    // Relation Type: 0=Price, 1=LineDisc, 2=MultiLineDisc, 3=EndDisc
    public RelationType RelationType { get; set; }

    // Account Relation: 0=Table (specific customer), 1=Group, 2=All
    public AccountCode AccountCode { get; set; }
    public string? AccountRelation { get; set; } // CustomerId or CustomerGroupId

    // Item Relation: 0=Table (specific item), 1=Group, 2=All
    public ItemCode ItemCode { get; set; }
    public string? ItemRelation { get; set; } // ItemId or ItemGroupId

    // Unit
    public string? UnitId { get; set; }

    // Quantity range for quantity breaks (Mengenstaffeln)
    public decimal FromQty { get; set; }
    public decimal? ToQty { get; set; } // NULL = infinite

    // Pricing/Discount values
    public decimal? Amount { get; set; } // Fixed price or discount amount
    public decimal? DiscountPercent1 { get; set; } // Primary discount percentage
    public decimal? DiscountPercent2 { get; set; } // Secondary discount percentage

    // Currency
    public string CurrencyCode { get; set; } = "EUR";

    // Validity period
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; } // NULL = no expiration

    // Priority and search control
    public bool SearchAgain { get; set; } // Continue searching after this rule

    // Audit
    public string? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? ModifiedBy { get; set; }
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
}

/// <summary>
/// AX 2012 Relation Types (Preisart)
/// </summary>
public enum RelationType
{
    PriceSales = 0,          // Preis (Verkauf)
    LineDiscSales = 1,       // Zeilenrabatt (Verkauf)
    MultiLineDiscSales = 2,  // Sammelrabatt (Verkauf)
    EndDiscSales = 3         // Verkaufsrabatt (Summe)
}

/// <summary>
/// Account Code - defines customer scope
/// </summary>
public enum AccountCode
{
    Table = 0,  // Tabelle - specific customer
    Group = 1,  // Gruppe - customer group
    All = 2     // Alle - all customers
}

/// <summary>
/// Item Code - defines item scope
/// </summary>
public enum ItemCode
{
    Table = 0,  // Tabelle - specific item
    Group = 1,  // Gruppe - item group
    All = 2     // Alle - all items
}

/// <summary>
/// Pricing calculation result
/// </summary>
public class PriceCalculationResult
{
    public decimal BasePrice { get; set; }
    public decimal FinalPrice { get; set; }
    public decimal LineDiscountPercent { get; set; }
    public decimal LineDiscountAmount { get; set; }
    public decimal MultiLineDiscountPercent { get; set; }
    public decimal MultiLineDiscountAmount { get; set; }
    public string? AppliedPriceAgreementId { get; set; }
    public string? AppliedLineDiscAgreementId { get; set; }
    public List<string> CalculationSteps { get; set; } = new();
}

/// <summary>
/// Discount calculation result for the entire order
/// </summary>
public class OrderDiscountResult
{
    public decimal MultiLineDiscountPercent { get; set; }
    public decimal MultiLineDiscountAmount { get; set; }
    public decimal EndDiscountPercent { get; set; }
    public decimal EndDiscountAmount { get; set; }
    public List<string> AppliedDiscounts { get; set; } = new();
}
