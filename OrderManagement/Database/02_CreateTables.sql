-- Order Management System Tables
-- AX 2012 R3 Compatible Schema

USE OrderManagement;
GO

-- =============================================
-- Master Data Tables
-- =============================================

-- Customers (analog zu CustTable in AX)
CREATE TABLE Customers (
    CustomerId NVARCHAR(20) PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    CustomerGroupId NVARCHAR(10),
    CurrencyCode NVARCHAR(3) DEFAULT 'EUR',
    PaymentTerms NVARCHAR(10),
    DeliveryMode NVARCHAR(10),
    DeliveryTerms NVARCHAR(10),
    AddressLine1 NVARCHAR(250),
    AddressLine2 NVARCHAR(250),
    City NVARCHAR(60),
    PostalCode NVARCHAR(10),
    Country NVARCHAR(10),
    Phone NVARCHAR(20),
    Email NVARCHAR(80),
    IsActive BIT DEFAULT 1,
    CreditLimit DECIMAL(18,2),
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    ModifiedDate DATETIME2 DEFAULT GETDATE()
);
GO

-- Customer Groups (analog zu CustGroup in AX)
CREATE TABLE CustomerGroups (
    CustomerGroupId NVARCHAR(10) PRIMARY KEY,
    CustomerGroupName NVARCHAR(60) NOT NULL,
    Description NVARCHAR(250)
);
GO

-- Items (analog zu InventTable in AX)
CREATE TABLE Items (
    ItemId NVARCHAR(20) PRIMARY KEY,
    ItemName NVARCHAR(100) NOT NULL,
    ItemGroupId NVARCHAR(10),
    SalesUnitId NVARCHAR(10),
    SalesPrice DECIMAL(18,4),
    CostPrice DECIMAL(18,4),
    IsActive BIT DEFAULT 1,
    IsSalesItem BIT DEFAULT 1,
    Description NVARCHAR(250),
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    ModifiedDate DATETIME2 DEFAULT GETDATE()
);
GO

-- Item Groups (analog zu InventItemGroup in AX)
CREATE TABLE ItemGroups (
    ItemGroupId NVARCHAR(10) PRIMARY KEY,
    ItemGroupName NVARCHAR(60) NOT NULL,
    Description NVARCHAR(250)
);
GO

-- Units of Measure (analog zu UnitOfMeasure in AX)
CREATE TABLE Units (
    UnitId NVARCHAR(10) PRIMARY KEY,
    UnitName NVARCHAR(60) NOT NULL,
    DecimalPrecision INT DEFAULT 2
);
GO

-- Unit Conversions (analog zu UnitConvert in AX)
CREATE TABLE UnitConversions (
    UnitConversionId INT IDENTITY(1,1) PRIMARY KEY,
    ItemId NVARCHAR(20),
    FromUnit NVARCHAR(10) NOT NULL,
    ToUnit NVARCHAR(10) NOT NULL,
    Factor DECIMAL(18,6) NOT NULL,
    FOREIGN KEY (ItemId) REFERENCES Items(ItemId),
    FOREIGN KEY (FromUnit) REFERENCES Units(UnitId),
    FOREIGN KEY (ToUnit) REFERENCES Units(UnitId)
);
GO

-- Currencies
CREATE TABLE Currencies (
    CurrencyCode NVARCHAR(3) PRIMARY KEY,
    CurrencyName NVARCHAR(60) NOT NULL
);
GO

-- Exchange Rates (analog zu ExchangeRate in AX)
CREATE TABLE ExchangeRates (
    ExchangeRateId INT IDENTITY(1,1) PRIMARY KEY,
    FromCurrency NVARCHAR(3) NOT NULL,
    ToCurrency NVARCHAR(3) NOT NULL,
    ValidFrom DATE NOT NULL,
    ExchangeRate DECIMAL(18,6) NOT NULL,
    FOREIGN KEY (FromCurrency) REFERENCES Currencies(CurrencyCode),
    FOREIGN KEY (ToCurrency) REFERENCES Currencies(CurrencyCode)
);
GO

-- Inventory on Hand (analog zu InventSum in AX)
CREATE TABLE InventoryOnHand (
    InventoryId INT IDENTITY(1,1) PRIMARY KEY,
    ItemId NVARCHAR(20) NOT NULL,
    WarehouseId NVARCHAR(10),
    QuantityOnHand DECIMAL(18,4) DEFAULT 0,
    QuantityReserved DECIMAL(18,4) DEFAULT 0,
    QuantityAvailable AS (QuantityOnHand - QuantityReserved) PERSISTED,
    LastUpdated DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY (ItemId) REFERENCES Items(ItemId)
);
GO

-- =============================================
-- Trade Agreements (Pricing) Tables - AX 2012 Logic
-- =============================================

-- Price/Discount Agreement Types
CREATE TABLE TradeAgreementTypes (
    RelationType INT PRIMARY KEY, -- AX Relation enum
    RelationTypeName NVARCHAR(50) NOT NULL,
    Description NVARCHAR(250)
);
GO

-- Insert AX 2012 Relation Types
INSERT INTO TradeAgreementTypes (RelationType, RelationTypeName, Description) VALUES
(0, 'PriceSales', 'Preis (Verkauf)'),
(1, 'LineDiscSales', 'Zeilenrabatt (Verkauf)'),
(2, 'MultiLineDiscSales', 'Sammelrabatt (Verkauf)'),
(3, 'EndDiscSales', 'Verkaufsrabatt (Summe)');
GO

-- Account Codes (Tabelle/Gruppe/Alle)
CREATE TABLE AccountCodes (
    AccountCode INT PRIMARY KEY,
    AccountCodeName NVARCHAR(20) NOT NULL
);
GO

INSERT INTO AccountCodes (AccountCode, AccountCodeName) VALUES
(0, 'Tabelle'),  -- Table (specific customer)
(1, 'Gruppe'),    -- Group (customer group)
(2, 'Alle');      -- All (all customers)
GO

-- Item Codes (Tabelle/Gruppe/Alle)
CREATE TABLE ItemCodes (
    ItemCode INT PRIMARY KEY,
    ItemCodeName NVARCHAR(20) NOT NULL
);
GO

INSERT INTO ItemCodes (ItemCode, ItemCodeName) VALUES
(0, 'Tabelle'),  -- Table (specific item)
(1, 'Gruppe'),    -- Group (item group)
(2, 'Alle');      -- All (all items)
GO

-- Trade Agreements (analog zu PriceDiscTable in AX)
CREATE TABLE TradeAgreements (
    TradeAgreementId INT IDENTITY(1,1) PRIMARY KEY,

    -- Relation Type
    RelationType INT NOT NULL, -- 0=Price, 1=LineDisc, 2=MultiLineDisc, 3=EndDisc

    -- Account Relation
    AccountCode INT NOT NULL, -- 0=Table, 1=Group, 2=All
    AccountRelation NVARCHAR(20), -- CustomerId or CustomerGroupId (NULL if All)

    -- Item Relation
    ItemCode INT NOT NULL, -- 0=Table, 1=Group, 2=All
    ItemRelation NVARCHAR(20), -- ItemId or ItemGroupId (NULL if All)

    -- Unit
    UnitId NVARCHAR(10),

    -- Quantity
    FromQty DECIMAL(18,4) DEFAULT 0, -- For quantity breaks
    ToQty DECIMAL(18,4), -- NULL = infinite

    -- Pricing/Discount values
    Amount DECIMAL(18,4), -- Price or Discount Amount
    DiscountPercent1 DECIMAL(18,4), -- Discount Percentage
    DiscountPercent2 DECIMAL(18,4), -- Additional discount

    -- Currency
    CurrencyCode NVARCHAR(3) DEFAULT 'EUR',

    -- Validity
    FromDate DATE NOT NULL,
    ToDate DATE, -- NULL = infinite

    -- Priority (for conflict resolution)
    SearchAgain BIT DEFAULT 0, -- Continue searching after this rule

    -- Audit
    CreatedBy NVARCHAR(50),
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    ModifiedBy NVARCHAR(50),
    ModifiedDate DATETIME2 DEFAULT GETDATE(),

    FOREIGN KEY (RelationType) REFERENCES TradeAgreementTypes(RelationType),
    FOREIGN KEY (AccountCode) REFERENCES AccountCodes(AccountCode),
    FOREIGN KEY (ItemCode) REFERENCES ItemCodes(ItemCode),
    FOREIGN KEY (UnitId) REFERENCES Units(UnitId)
);
GO

-- Index for performance (searching by customer/item)
CREATE NONCLUSTERED INDEX IX_TradeAgreements_Search
ON TradeAgreements(RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, FromDate, ToDate);
GO

-- =============================================
-- Sales Orders
-- =============================================

-- Sales Order Header (analog zu SalesTable in AX)
CREATE TABLE SalesOrders (
    SalesOrderId INT IDENTITY(1,1) PRIMARY KEY,
    OrderNumber NVARCHAR(20) UNIQUE NOT NULL,
    CustomerId NVARCHAR(20) NOT NULL,
    OrderDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    RequestedDeliveryDate DATE,
    ConfirmedDeliveryDate DATE,

    -- Status (analog zu SalesStatus in AX)
    Status INT NOT NULL DEFAULT 0, -- 0=Draft, 1=Pending, 2=Confirmed, 3=Processing, 4=Delivered, 5=Invoiced, 9=Cancelled

    -- Currency
    CurrencyCode NVARCHAR(3) DEFAULT 'EUR',
    ExchangeRate DECIMAL(18,6) DEFAULT 1.0,

    -- Payment/Delivery Terms
    PaymentTerms NVARCHAR(10),
    DeliveryMode NVARCHAR(10),
    DeliveryTerms NVARCHAR(10),

    -- Delivery Address
    DeliveryName NVARCHAR(100),
    DeliveryAddressLine1 NVARCHAR(250),
    DeliveryAddressLine2 NVARCHAR(250),
    DeliveryCity NVARCHAR(60),
    DeliveryPostalCode NVARCHAR(10),
    DeliveryCountry NVARCHAR(10),

    -- Totals
    SubTotal DECIMAL(18,4) DEFAULT 0,
    LineDiscountTotal DECIMAL(18,4) DEFAULT 0,
    MultiLineDiscountTotal DECIMAL(18,4) DEFAULT 0,
    EndDiscountTotal DECIMAL(18,4) DEFAULT 0,
    TaxTotal DECIMAL(18,4) DEFAULT 0,
    Total DECIMAL(18,4) DEFAULT 0,

    -- Notes
    Notes NVARCHAR(MAX),
    InternalNotes NVARCHAR(MAX),

    -- Workflow
    RequiresApproval BIT DEFAULT 0,
    ApprovedBy NVARCHAR(50),
    ApprovedDate DATETIME2,

    -- Audit
    CreatedBy NVARCHAR(50) NOT NULL,
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    ModifiedBy NVARCHAR(50),
    ModifiedDate DATETIME2 DEFAULT GETDATE(),

    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    FOREIGN KEY (CurrencyCode) REFERENCES Currencies(CurrencyCode)
);
GO

-- Sales Order Lines (analog zu SalesLine in AX)
CREATE TABLE SalesOrderLines (
    SalesOrderLineId INT IDENTITY(1,1) PRIMARY KEY,
    SalesOrderId INT NOT NULL,
    LineNumber INT NOT NULL,

    -- Item
    ItemId NVARCHAR(20) NOT NULL,
    ItemName NVARCHAR(100),
    Description NVARCHAR(250),

    -- Quantity
    Quantity DECIMAL(18,4) NOT NULL,
    UnitId NVARCHAR(10) NOT NULL,

    -- Pricing (from Trade Agreements)
    UnitPrice DECIMAL(18,4) NOT NULL,
    BasePrice DECIMAL(18,4), -- Before discounts

    -- Discounts (AX 2012 style)
    LineDiscountPercent DECIMAL(18,4) DEFAULT 0,
    LineDiscountAmount DECIMAL(18,4) DEFAULT 0,
    MultiLineDiscountPercent DECIMAL(18,4) DEFAULT 0,
    MultiLineDiscountAmount DECIMAL(18,4) DEFAULT 0,

    -- Totals
    NetAmount AS (Quantity * UnitPrice * (1 - LineDiscountPercent/100) - LineDiscountAmount - MultiLineDiscountAmount) PERSISTED,
    TaxPercent DECIMAL(18,4) DEFAULT 0,
    TaxAmount DECIMAL(18,4) DEFAULT 0,
    TotalAmount AS (Quantity * UnitPrice * (1 - LineDiscountPercent/100) - LineDiscountAmount - MultiLineDiscountAmount + TaxAmount) PERSISTED,

    -- Delivery
    RequestedDeliveryDate DATE,
    ConfirmedDeliveryDate DATE,

    -- Warehouse
    WarehouseId NVARCHAR(10),

    -- Status
    Status INT DEFAULT 0, -- 0=Open, 1=Delivered, 2=Invoiced, 9=Cancelled

    -- Audit
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    ModifiedDate DATETIME2 DEFAULT GETDATE(),

    FOREIGN KEY (SalesOrderId) REFERENCES SalesOrders(SalesOrderId) ON DELETE CASCADE,
    FOREIGN KEY (ItemId) REFERENCES Items(ItemId),
    FOREIGN KEY (UnitId) REFERENCES Units(UnitId)
);
GO

-- Index for performance
CREATE NONCLUSTERED INDEX IX_SalesOrderLines_SalesOrderId
ON SalesOrderLines(SalesOrderId);
GO

-- =============================================
-- User Management
-- =============================================

-- Users
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    IsActive BIT DEFAULT 1,
    LastLogin DATETIME2,
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    ModifiedDate DATETIME2 DEFAULT GETDATE()
);
GO

-- Roles
CREATE TABLE Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) UNIQUE NOT NULL,
    Description NVARCHAR(250)
);
GO

INSERT INTO Roles (RoleName, Description) VALUES
('Admin', 'System Administrator - Full Access'),
('SalesManager', 'Sales Manager - Approve Orders, View All'),
('SalesRep', 'Sales Representative - Create/Edit Own Orders'),
('Viewer', 'Read-only Access');
GO

-- User Roles (many-to-many)
CREATE TABLE UserRoles (
    UserRoleId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    RoleId INT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId) ON DELETE CASCADE,
    UNIQUE (UserId, RoleId)
);
GO

-- =============================================
-- Audit Log
-- =============================================

CREATE TABLE AuditLog (
    AuditLogId INT IDENTITY(1,1) PRIMARY KEY,
    EntityType NVARCHAR(50) NOT NULL, -- SalesOrder, Customer, etc.
    EntityId NVARCHAR(50) NOT NULL,
    Action NVARCHAR(20) NOT NULL, -- Create, Update, Delete
    UserId INT,
    Username NVARCHAR(50),
    Changes NVARCHAR(MAX), -- JSON format
    Timestamp DATETIME2 DEFAULT GETDATE(),
    IpAddress NVARCHAR(50),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO

-- Index for audit queries
CREATE NONCLUSTERED INDEX IX_AuditLog_Entity
ON AuditLog(EntityType, EntityId, Timestamp DESC);
GO

-- =============================================
-- Order Templates
-- =============================================

CREATE TABLE OrderTemplates (
    TemplateId INT IDENTITY(1,1) PRIMARY KEY,
    TemplateName NVARCHAR(100) NOT NULL,
    CustomerId NVARCHAR(20),
    Description NVARCHAR(250),
    IsPublic BIT DEFAULT 0,
    CreatedBy NVARCHAR(50) NOT NULL,
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);
GO

CREATE TABLE OrderTemplateLines (
    TemplateLineId INT IDENTITY(1,1) PRIMARY KEY,
    TemplateId INT NOT NULL,
    ItemId NVARCHAR(20) NOT NULL,
    Quantity DECIMAL(18,4) NOT NULL,
    UnitId NVARCHAR(10) NOT NULL,
    LineNumber INT NOT NULL,
    FOREIGN KEY (TemplateId) REFERENCES OrderTemplates(TemplateId) ON DELETE CASCADE,
    FOREIGN KEY (ItemId) REFERENCES Items(ItemId),
    FOREIGN KEY (UnitId) REFERENCES Units(UnitId)
);
GO

-- =============================================
-- Number Sequences (for OrderNumber generation)
-- =============================================

CREATE TABLE NumberSequences (
    NumberSequenceId INT IDENTITY(1,1) PRIMARY KEY,
    SequenceName NVARCHAR(50) UNIQUE NOT NULL,
    Prefix NVARCHAR(10),
    NextNumber INT NOT NULL DEFAULT 1,
    Format NVARCHAR(50) -- e.g., 'SO-{0:D6}' -> SO-000001
);
GO

INSERT INTO NumberSequences (SequenceName, Prefix, NextNumber, Format) VALUES
('SalesOrder', 'SO-', 1, 'SO-{0:D6}');
GO

PRINT 'All tables created successfully';
GO
