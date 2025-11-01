namespace OrderManagement.API.Models;

// ==================== MASTER DATA ====================

public class Customer
{
    public string CustomerId { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string? CustomerGroupId { get; set; }
    public string CurrencyCode { get; set; } = "EUR";
    public string? PaymentTerms { get; set; }
    public string? DeliveryMode { get; set; }
    public string? DeliveryTerms { get; set; }
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal? CreditLimit { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
}

public class CustomerGroup
{
    public string CustomerGroupId { get; set; } = "";
    public string CustomerGroupName { get; set; } = "";
    public string? Description { get; set; }
}

public class Item
{
    public string ItemId { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string? ItemGroupId { get; set; }
    public string? SalesUnitId { get; set; }
    public decimal SalesPrice { get; set; }
    public decimal CostPrice { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsSalesItem { get; set; } = true;
    public string? Description { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
}

public class ItemGroup
{
    public string ItemGroupId { get; set; } = "";
    public string ItemGroupName { get; set; } = "";
    public string? Description { get; set; }
}

public class Unit
{
    public string UnitId { get; set; } = "";
    public string UnitName { get; set; } = "";
    public int DecimalPrecision { get; set; } = 2;
}

public class Currency
{
    public string CurrencyCode { get; set; } = "";
    public string CurrencyName { get; set; } = "";
}

public class InventoryOnHand
{
    public int InventoryId { get; set; }
    public string ItemId { get; set; } = "";
    public string? WarehouseId { get; set; }
    public decimal QuantityOnHand { get; set; }
    public decimal QuantityReserved { get; set; }
    public decimal QuantityAvailable => QuantityOnHand - QuantityReserved;
    public DateTime LastUpdated { get; set; } = DateTime.Now;
}

// ==================== SALES ORDERS ====================

public class SalesOrder
{
    public int SalesOrderId { get; set; }
    public string OrderNumber { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public DateTime OrderDate { get; set; } = DateTime.Today;
    public DateTime? RequestedDeliveryDate { get; set; }
    public DateTime? ConfirmedDeliveryDate { get; set; }

    public SalesOrderStatus Status { get; set; } = SalesOrderStatus.Draft;

    public string CurrencyCode { get; set; } = "EUR";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public string? PaymentTerms { get; set; }
    public string? DeliveryMode { get; set; }
    public string? DeliveryTerms { get; set; }

    public string? DeliveryName { get; set; }
    public string? DeliveryAddressLine1 { get; set; }
    public string? DeliveryAddressLine2 { get; set; }
    public string? DeliveryCity { get; set; }
    public string? DeliveryPostalCode { get; set; }
    public string? DeliveryCountry { get; set; }

    public decimal SubTotal { get; set; }
    public decimal LineDiscountTotal { get; set; }
    public decimal MultiLineDiscountTotal { get; set; }
    public decimal EndDiscountTotal { get; set; }
    public decimal TaxTotal { get; set; }
    public decimal Total { get; set; }

    public string? Notes { get; set; }
    public string? InternalNotes { get; set; }

    public bool RequiresApproval { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }

    public string CreatedBy { get; set; } = "";
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string? ModifiedBy { get; set; }
    public DateTime ModifiedDate { get; set; } = DateTime.Now;

    // Navigation
    public List<SalesOrderLine> Lines { get; set; } = new();
}

public class SalesOrderLine
{
    public int SalesOrderLineId { get; set; }
    public int SalesOrderId { get; set; }
    public int LineNumber { get; set; }

    public string ItemId { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string? Description { get; set; }

    public decimal Quantity { get; set; }
    public string UnitId { get; set; } = "";

    public decimal UnitPrice { get; set; }
    public decimal? BasePrice { get; set; }

    public decimal LineDiscountPercent { get; set; }
    public decimal LineDiscountAmount { get; set; }
    public decimal MultiLineDiscountPercent { get; set; }
    public decimal MultiLineDiscountAmount { get; set; }

    public decimal NetAmount { get; set; } // Computed in DB
    public decimal TaxPercent { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; } // Computed in DB

    public DateTime? RequestedDeliveryDate { get; set; }
    public DateTime? ConfirmedDeliveryDate { get; set; }

    public string? WarehouseId { get; set; }
    public SalesLineStatus Status { get; set; } = SalesLineStatus.Open;

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
}

public enum SalesOrderStatus
{
    Draft = 0,
    Pending = 1,
    Confirmed = 2,
    Processing = 3,
    Delivered = 4,
    Invoiced = 5,
    Cancelled = 9
}

public enum SalesLineStatus
{
    Open = 0,
    Delivered = 1,
    Invoiced = 2,
    Cancelled = 9
}

// ==================== USER MANAGEMENT ====================

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLogin { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime ModifiedDate { get; set; } = DateTime.Now;

    // Navigation
    public List<UserRole> UserRoles { get; set; } = new();
}

public class Role
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = "";
    public string? Description { get; set; }
}

public class UserRole
{
    public int UserRoleId { get; set; }
    public int UserId { get; set; }
    public int RoleId { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}

// ==================== AUDIT ====================

public class AuditLog
{
    public int AuditLogId { get; set; }
    public string EntityType { get; set; } = "";
    public string EntityId { get; set; } = "";
    public string Action { get; set; } = "";
    public int? UserId { get; set; }
    public string? Username { get; set; }
    public string? Changes { get; set; } // JSON
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string? IpAddress { get; set; }
}

// ==================== NUMBER SEQUENCES ====================

public class NumberSequence
{
    public int NumberSequenceId { get; set; }
    public string SequenceName { get; set; } = "";
    public string? Prefix { get; set; }
    public int NextNumber { get; set; }
    public string? Format { get; set; }
}

// ==================== DTOs ====================

public class LoginRequest
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public class LoginResponse
{
    public string Token { get; set; } = "";
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public List<string> Roles { get; set; } = new();
}

public class CreateSalesOrderRequest
{
    public string CustomerId { get; set; } = "";
    public DateTime? RequestedDeliveryDate { get; set; }
    public string? Notes { get; set; }
    public List<CreateSalesOrderLineRequest> Lines { get; set; } = new();
}

public class CreateSalesOrderLineRequest
{
    public string ItemId { get; set; } = "";
    public decimal Quantity { get; set; }
    public string UnitId { get; set; } = "";
    public DateTime? RequestedDeliveryDate { get; set; }
}

public class SalesOrderResponse
{
    public int SalesOrderId { get; set; }
    public string OrderNumber { get; set; } = "";
    public string CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = "";
    public decimal Total { get; set; }
    public string CurrencyCode { get; set; } = "";
    public List<SalesOrderLineResponse> Lines { get; set; } = new();
}

public class SalesOrderLineResponse
{
    public int LineNumber { get; set; }
    public string ItemId { get; set; } = "";
    public string ItemName { get; set; } = "";
    public decimal Quantity { get; set; }
    public string UnitId { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public decimal LineDiscountPercent { get; set; }
    public decimal NetAmount { get; set; }
    public decimal TotalAmount { get; set; }
}

public class PriceCalculationRequest
{
    public string CustomerId { get; set; } = "";
    public string ItemId { get; set; } = "";
    public decimal Quantity { get; set; }
    public string UnitId { get; set; } = "";
}

public class PricingSimulationRequest
{
    public SimulationInput A { get; set; } = new();
    public SimulationInput B { get; set; } = new();
    public string? CurrencyCode { get; set; }
    public DateTime? Date { get; set; }
}

public class SimulationInput
{
    public string CustomerId { get; set; } = "";
    public string ItemId { get; set; } = "";
    public decimal Quantity { get; set; }
    public string UnitId { get; set; } = "";
}

public class NextBreakRequest
{
    public string CustomerId { get; set; } = "";
    public string ItemId { get; set; } = "";
    public decimal Quantity { get; set; }
    public string UnitId { get; set; } = "";
    public string CurrencyCode { get; set; } = "EUR";
    public int MaxSuggestions { get; set; } = 3;
}

public class NextBreakSuggestion
{
    public decimal FromQty { get; set; }
    public decimal PricePerUnit { get; set; }
    public string? AgreementId { get; set; }
}
