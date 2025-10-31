-- Seed Data for Order Management System
-- Demo data for testing

USE OrderManagement;
GO

-- =============================================
-- Units of Measure
-- =============================================

INSERT INTO Units (UnitId, UnitName, DecimalPrecision) VALUES
('PCS', 'Stück', 0),
('KG', 'Kilogramm', 2),
('L', 'Liter', 2),
('M', 'Meter', 2),
('BOX', 'Karton', 0),
('PAL', 'Palette', 0),
('M2', 'Quadratmeter', 2),
('M3', 'Kubikmeter', 3);
GO

-- =============================================
-- Currencies
-- =============================================

INSERT INTO Currencies (CurrencyCode, CurrencyName) VALUES
('EUR', 'Euro'),
('USD', 'US Dollar'),
('GBP', 'British Pound'),
('CHF', 'Schweizer Franken');
GO

-- Exchange Rates (EUR base)
INSERT INTO ExchangeRates (FromCurrency, ToCurrency, ValidFrom, ExchangeRate) VALUES
('EUR', 'USD', '2024-01-01', 1.1000),
('EUR', 'GBP', '2024-01-01', 0.8500),
('EUR', 'CHF', '2024-01-01', 0.9500),
('USD', 'EUR', '2024-01-01', 0.9091),
('GBP', 'EUR', '2024-01-01', 1.1765),
('CHF', 'EUR', '2024-01-01', 1.0526);
GO

-- =============================================
-- Customer Groups
-- =============================================

INSERT INTO CustomerGroups (CustomerGroupId, CustomerGroupName, Description) VALUES
('RETAIL', 'Einzelhandel', 'Retail customers'),
('WHOLESALE', 'Großhandel', 'Wholesale customers'),
('VIP', 'VIP Kunden', 'VIP/Premium customers'),
('EXPORT', 'Export', 'Export customers');
GO

-- =============================================
-- Customers
-- =============================================

INSERT INTO Customers (CustomerId, CustomerName, CustomerGroupId, CurrencyCode, PaymentTerms,
    AddressLine1, City, PostalCode, Country, Phone, Email, CreditLimit) VALUES
('CUST-001', 'Müller GmbH', 'WHOLESALE', 'EUR', 'NET30', 'Hauptstraße 123', 'München', '80331', 'DE', '+49-89-12345', 'info@mueller-gmbh.de', 50000.00),
('CUST-002', 'Schmidt & Co', 'RETAIL', 'EUR', 'NET14', 'Bahnhofstraße 45', 'Berlin', '10115', 'DE', '+49-30-67890', 'kontakt@schmidt-co.de', 20000.00),
('CUST-003', 'Weber Industries', 'VIP', 'EUR', 'NET45', 'Industrieweg 88', 'Frankfurt', '60311', 'DE', '+49-69-55555', 'sales@weber-ind.com', 100000.00),
('CUST-004', 'Fischer Trading', 'WHOLESALE', 'EUR', 'NET30', 'Marktplatz 7', 'Hamburg', '20095', 'DE', '+49-40-99999', 'order@fischer.de', 75000.00),
('CUST-005', 'Becker Handels AG', 'RETAIL', 'EUR', 'NET14', 'Ringstraße 34', 'Köln', '50667', 'DE', '+49-221-77777', 'info@becker-ag.de', 30000.00),
('CUST-006', 'Hoffmann Export Ltd', 'EXPORT', 'USD', 'NET30', '123 Export Street', 'New York', '10001', 'US', '+1-212-5555', 'orders@hoffmann-us.com', 150000.00),
('CUST-007', 'Schulz Großmarkt', 'WHOLESALE', 'EUR', 'NET21', 'Großmarktstraße 99', 'Stuttgart', '70173', 'DE', '+49-711-44444', 'einkauf@schulz.de', 60000.00),
('CUST-008', 'Klein Retail GmbH', 'RETAIL', 'EUR', 'NET14', 'Einkaufsstraße 12', 'Düsseldorf', '40210', 'DE', '+49-211-33333', 'bestellung@klein.de', 25000.00),
('CUST-009', 'Meyer Premium', 'VIP', 'CHF', 'NET60', 'Bahnhofplatz 5', 'Zürich', '8001', 'CH', '+41-44-22222', 'vip@meyer.ch', 200000.00),
('CUST-010', 'Wagner Handel', 'WHOLESALE', 'EUR', 'NET30', 'Handelsweg 56', 'Leipzig', '04109', 'DE', '+49-341-88888', 'info@wagner.de', 45000.00);
GO

-- =============================================
-- Item Groups
-- =============================================

INSERT INTO ItemGroups (ItemGroupId, ItemGroupName, Description) VALUES
('ELEC', 'Elektronik', 'Electronic goods'),
('TOOL', 'Werkzeuge', 'Tools and equipment'),
('OFFICE', 'Bürobedarf', 'Office supplies'),
('FURN', 'Möbel', 'Furniture'),
('COMP', 'Computer', 'Computer hardware');
GO

-- =============================================
-- Items
-- =============================================

INSERT INTO Items (ItemId, ItemName, ItemGroupId, SalesUnitId, SalesPrice, CostPrice, Description) VALUES
-- Electronics
('ITEM-1001', 'Wireless Mouse', 'ELEC', 'PCS', 29.99, 15.00, 'Ergonomic wireless mouse'),
('ITEM-1002', 'USB-C Cable 2m', 'ELEC', 'PCS', 12.99, 5.00, 'High-speed USB-C charging cable'),
('ITEM-1003', 'Bluetooth Speaker', 'ELEC', 'PCS', 79.99, 40.00, 'Portable Bluetooth speaker'),
('ITEM-1004', 'LED Desk Lamp', 'ELEC', 'PCS', 39.99, 20.00, 'Adjustable LED desk lamp'),
('ITEM-1005', 'Power Bank 20000mAh', 'ELEC', 'PCS', 49.99, 25.00, 'Fast-charging power bank'),

-- Tools
('ITEM-2001', 'Screwdriver Set', 'TOOL', 'BOX', 24.99, 12.00, '12-piece precision screwdriver set'),
('ITEM-2002', 'Cordless Drill', 'TOOL', 'PCS', 149.99, 75.00, '18V cordless drill with battery'),
('ITEM-2003', 'Measuring Tape 5m', 'TOOL', 'PCS', 9.99, 4.00, 'Professional measuring tape'),
('ITEM-2004', 'Tool Box', 'TOOL', 'PCS', 59.99, 30.00, 'Large tool storage box'),
('ITEM-2005', 'Hammer Set', 'TOOL', 'BOX', 34.99, 18.00, '3-piece hammer set'),

-- Office Supplies
('ITEM-3001', 'Paper A4 500 Sheets', 'OFFICE', 'BOX', 4.99, 2.50, 'Copy paper A4 80g/m²'),
('ITEM-3002', 'Ballpoint Pen Pack', 'OFFICE', 'BOX', 7.99, 3.00, '10 blue ballpoint pens'),
('ITEM-3003', 'Notebook A5', 'OFFICE', 'PCS', 3.49, 1.50, 'Ruled notebook 100 pages'),
('ITEM-3004', 'Stapler Heavy Duty', 'OFFICE', 'PCS', 19.99, 10.00, 'Metal stapler for up to 50 sheets'),
('ITEM-3005', 'File Folders Pack', 'OFFICE', 'BOX', 12.99, 6.00, '25 manila file folders'),

-- Furniture
('ITEM-4001', 'Office Chair Ergo', 'FURN', 'PCS', 299.99, 150.00, 'Ergonomic office chair with lumbar support'),
('ITEM-4002', 'Standing Desk 160cm', 'FURN', 'PCS', 599.99, 300.00, 'Electric height-adjustable desk'),
('ITEM-4003', 'Bookshelf 5 Tier', 'FURN', 'PCS', 149.99, 75.00, 'Wooden bookshelf 180cm height'),
('ITEM-4004', 'Monitor Stand', 'FURN', 'PCS', 39.99, 20.00, 'Adjustable monitor stand with storage'),
('ITEM-4005', 'Filing Cabinet', 'FURN', 'PCS', 199.99, 100.00, '4-drawer metal filing cabinet'),

-- Computer Hardware
('ITEM-5001', 'Laptop 15 inch', 'COMP', 'PCS', 899.99, 500.00, 'Business laptop with 16GB RAM'),
('ITEM-5002', 'Monitor 27 inch', 'COMP', 'PCS', 349.99, 180.00, '4K UHD monitor'),
('ITEM-5003', 'Mechanical Keyboard', 'COMP', 'PCS', 129.99, 65.00, 'RGB mechanical gaming keyboard'),
('ITEM-5004', 'Webcam HD', 'COMP', 'PCS', 69.99, 35.00, '1080p webcam with microphone'),
('ITEM-5005', 'External SSD 1TB', 'COMP', 'PCS', 119.99, 60.00, 'Portable SSD USB 3.2');
GO

-- =============================================
-- Unit Conversions
-- =============================================

INSERT INTO UnitConversions (ItemId, FromUnit, ToUnit, Factor) VALUES
-- Box to Pieces conversions
('ITEM-2001', 'BOX', 'PCS', 12.0),  -- Screwdriver Set: 1 Box = 12 PCS
('ITEM-2005', 'BOX', 'PCS', 3.0),   -- Hammer Set: 1 Box = 3 PCS
('ITEM-3001', 'BOX', 'PCS', 500.0), -- Paper: 1 Box = 500 Sheets
('ITEM-3002', 'BOX', 'PCS', 10.0),  -- Pens: 1 Box = 10 PCS
('ITEM-3005', 'BOX', 'PCS', 25.0);  -- File Folders: 1 Box = 25 PCS
GO

-- =============================================
-- Inventory On Hand
-- =============================================

INSERT INTO InventoryOnHand (ItemId, WarehouseId, QuantityOnHand, QuantityReserved) VALUES
('ITEM-1001', 'WH-01', 500, 50),
('ITEM-1002', 'WH-01', 1000, 100),
('ITEM-1003', 'WH-01', 250, 25),
('ITEM-1004', 'WH-01', 300, 30),
('ITEM-1005', 'WH-01', 400, 40),
('ITEM-2001', 'WH-01', 200, 20),
('ITEM-2002', 'WH-01', 150, 15),
('ITEM-2003', 'WH-01', 600, 50),
('ITEM-2004', 'WH-01', 180, 20),
('ITEM-2005', 'WH-01', 120, 10),
('ITEM-3001', 'WH-01', 2000, 200),
('ITEM-3002', 'WH-01', 1500, 150),
('ITEM-3003', 'WH-01', 800, 80),
('ITEM-3004', 'WH-01', 300, 30),
('ITEM-3005', 'WH-01', 500, 50),
('ITEM-4001', 'WH-01', 80, 10),
('ITEM-4002', 'WH-01', 50, 5),
('ITEM-4003', 'WH-01', 100, 10),
('ITEM-4004', 'WH-01', 200, 20),
('ITEM-4005', 'WH-01', 60, 5),
('ITEM-5001', 'WH-01', 100, 10),
('ITEM-5002', 'WH-01', 150, 15),
('ITEM-5003', 'WH-01', 200, 20),
('ITEM-5004', 'WH-01', 180, 18),
('ITEM-5005', 'WH-01', 250, 25);
GO

-- =============================================
-- Trade Agreements (AX 2012 Style Pricing)
-- =============================================

-- Price Agreements (RelationType = 0)
-- VIP Customer specific prices (Table/Table)
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, Amount, CurrencyCode, FromDate) VALUES
(0, 0, 'CUST-003', 0, 'ITEM-5001', 'PCS', 0, 849.99, 'EUR', '2024-01-01'), -- Weber Industries: Laptop discount
(0, 0, 'CUST-003', 0, 'ITEM-5002', 'PCS', 0, 319.99, 'EUR', '2024-01-01'), -- Weber Industries: Monitor discount
(0, 0, 'CUST-009', 0, 'ITEM-4001', 'PCS', 0, 269.99, 'EUR', '2024-01-01'); -- Meyer Premium: Chair discount

-- VIP Group prices (Group/All)
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, Amount, CurrencyCode, FromDate) VALUES
(0, 1, 'VIP', 2, NULL, 'PCS', 0, NULL, 'EUR', '2024-01-01'); -- VIP gets 10% off everything via line discount

-- Wholesale group prices for computer items (Group/Group)
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, Amount, CurrencyCode, FromDate) VALUES
(0, 1, 'WHOLESALE', 1, 'COMP', 'PCS', 0, NULL, 'EUR', '2024-01-01'); -- Wholesale gets special price on computers

-- Quantity-based pricing (Staffelpreise)
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, ToQty, Amount, CurrencyCode, FromDate) VALUES
(0, 2, NULL, 0, 'ITEM-1001', 'PCS', 10, 49, 27.99, 'EUR', '2024-01-01'),  -- Mouse: 10-49 pcs
(0, 2, NULL, 0, 'ITEM-1001', 'PCS', 50, 99, 25.99, 'EUR', '2024-01-01'),  -- Mouse: 50-99 pcs
(0, 2, NULL, 0, 'ITEM-1001', 'PCS', 100, NULL, 23.99, 'EUR', '2024-01-01'), -- Mouse: 100+ pcs

(0, 2, NULL, 0, 'ITEM-3001', 'BOX', 10, 49, 4.49, 'EUR', '2024-01-01'),   -- Paper: 10-49 boxes
(0, 2, NULL, 0, 'ITEM-3001', 'BOX', 50, 99, 3.99, 'EUR', '2024-01-01'),   -- Paper: 50-99 boxes
(0, 2, NULL, 0, 'ITEM-3001', 'BOX', 100, NULL, 3.49, 'EUR', '2024-01-01'); -- Paper: 100+ boxes

-- Line Discount Agreements (RelationType = 1)
-- VIP customers get 10% line discount on all items
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, DiscountPercent1, CurrencyCode, FromDate) VALUES
(1, 1, 'VIP', 2, NULL, NULL, 0, 10.0, 'EUR', '2024-01-01');

-- Wholesale customers get 5% on electronics
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, DiscountPercent1, CurrencyCode, FromDate) VALUES
(1, 1, 'WHOLESALE', 1, 'ELEC', NULL, 0, 5.0, 'EUR', '2024-01-01');

-- Specific customer discount on office supplies
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, DiscountPercent1, CurrencyCode, FromDate) VALUES
(1, 0, 'CUST-001', 1, 'OFFICE', NULL, 0, 15.0, 'EUR', '2024-01-01'); -- Müller GmbH: 15% on office

-- Quantity-based line discounts
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, ToQty, DiscountPercent1, CurrencyCode, FromDate) VALUES
(1, 2, NULL, 0, 'ITEM-2002', NULL, 5, 9, 5.0, 'EUR', '2024-01-01'),   -- Drill: 5-9 pcs = 5%
(1, 2, NULL, 0, 'ITEM-2002', NULL, 10, 19, 8.0, 'EUR', '2024-01-01'), -- Drill: 10-19 pcs = 8%
(1, 2, NULL, 0, 'ITEM-2002', NULL, 20, NULL, 12.0, 'EUR', '2024-01-01'); -- Drill: 20+ pcs = 12%

-- Multi-Line Discount Agreements (RelationType = 2)
-- Buy 5 or more different items, get 3% off total
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, DiscountPercent1, CurrencyCode, FromDate) VALUES
(2, 2, NULL, 2, NULL, NULL, 5, 3.0, 'EUR', '2024-01-01');

-- Wholesale customers: 5+ lines = 5% additional
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, DiscountPercent1, CurrencyCode, FromDate) VALUES
(2, 1, 'WHOLESALE', 2, NULL, NULL, 5, 5.0, 'EUR', '2024-01-01');

-- End Discount Agreements (RelationType = 3)
-- Total order value discounts
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, DiscountPercent1, CurrencyCode, FromDate) VALUES
(3, 2, NULL, 2, NULL, NULL, 1000, 2.0, 'EUR', '2024-01-01'),  -- Order >= 1000 EUR: 2% off
(3, 2, NULL, 2, NULL, NULL, 5000, 5.0, 'EUR', '2024-01-01'),  -- Order >= 5000 EUR: 5% off
(3, 2, NULL, 2, NULL, NULL, 10000, 8.0, 'EUR', '2024-01-01'); -- Order >= 10000 EUR: 8% off

-- VIP customers: additional end discount
INSERT INTO TradeAgreements (RelationType, AccountCode, AccountRelation, ItemCode, ItemRelation, UnitId, FromQty, DiscountPercent1, CurrencyCode, FromDate) VALUES
(3, 1, 'VIP', 2, NULL, NULL, 2000, 3.0, 'EUR', '2024-01-01');

-- =============================================
-- Demo Users (Password: all same - "Demo123!")
-- Hash generated with BCrypt for "Demo123!"
-- =============================================

INSERT INTO Users (Username, Email, PasswordHash, FirstName, LastName) VALUES
('admin', 'admin@company.com', '$2a$11$XM5P4pqPqxP6E8xP5sZ8Ae9XtDQJq7U3rI5tZYvW5F8zJxI5mN8Gi', 'Admin', 'User'),
('manager', 'manager@company.com', '$2a$11$XM5P4pqPqxP6E8xP5sZ8Ae9XtDQJq7U3rI5tZYvW5F8zJxI5mN8Gi', 'Sales', 'Manager'),
('sales1', 'sales1@company.com', '$2a$11$XM5P4pqPqxP6E8xP5sZ8Ae9XtDQJq7U3rI5tZYvW5F8zJxI5mN8Gi', 'John', 'Sales'),
('sales2', 'sales2@company.com', '$2a$11$XM5P4pqPqxP6E8xP5sZ8Ae9XtDQJq7U3rI5tZYvW5F8zJxI5mN8Gi', 'Jane', 'Sales'),
('viewer', 'viewer@company.com', '$2a$11$XM5P4pqPqxP6E8xP5sZ8Ae9XtDQJq7U3rI5tZYvW5F8zJxI5mN8Gi', 'View', 'Only');
GO

INSERT INTO UserRoles (UserId, RoleId) VALUES
(1, 1), -- admin -> Admin
(2, 2), -- manager -> SalesManager
(3, 3), -- sales1 -> SalesRep
(4, 3), -- sales2 -> SalesRep
(5, 4); -- viewer -> Viewer
GO

PRINT 'Seed data inserted successfully';
PRINT '';
PRINT 'Demo Users (all passwords: Demo123!):';
PRINT '  admin@company.com - Full Access';
PRINT '  manager@company.com - Sales Manager';
PRINT '  sales1@company.com - Sales Rep';
PRINT '  sales2@company.com - Sales Rep';
PRINT '  viewer@company.com - Read-only';
GO
