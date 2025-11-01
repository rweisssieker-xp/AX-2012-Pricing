# Order Management System - User Manual

## Table of Contents

1. [Introduction](#introduction)
2. [System Overview](#system-overview)
3. [Installation & Setup](#installation--setup)
4. [Architecture](#architecture)
5. [Features](#features)
6. [API Documentation](#api-documentation)
7. [Pricing Engine](#pricing-engine)
8. [Frontend Guide](#frontend-guide)
9. [Configuration](#configuration)
10. [Troubleshooting](#troubleshooting)
11. [Best Practices](#best-practices)
12. [Appendix](#appendix)

---

## Introduction

The **Order Management System** is a web-based order entry application with fully replicated **Microsoft Dynamics AX 2012 R3 CU13 pricing logic**. This system provides a complete solution for managing sales orders, customers, items, and trade agreements with AX 2012-compatible pricing calculations.

### Key Highlights

- ✅ **AX 2012 R3 CU13 Compatible Pricing Engine** - Complete trade agreement logic
- ✅ **Web-based Order Entry** - Modern React frontend with Material-UI
- ✅ **RESTful API** - .NET 8 Web API with Swagger documentation
- ✅ **Multi-user Support** - Designed for 40+ concurrent users
- ✅ **Real-time Pricing** - Instant price calculations with detailed traces
- ✅ **Trade Agreement Management** - Import/export, analysis, and recommendations

---

## System Overview

### Technology Stack

#### Backend
- **.NET 8.0** - Latest LTS framework
- **Entity Framework Core 9** - ORM for database access
- **SQL Server 2019+** - Relational database
- **Serilog** - Structured logging
- **QuestPDF** - PDF generation for order confirmations
- **Swagger/OpenAPI** - API documentation

#### Frontend
- **React 18** with TypeScript
- **Material-UI (MUI)** - Component library
- **React Query** - Data fetching and caching
- **React Router** - Navigation
- **Axios** - HTTP client
- **Vite** - Build tool and dev server

#### Database
- **SQL Server 2019+** (or SQL Server Express)
- **20+ tables** with AX 2012-compatible schema
- **Trade Agreements** with full hierarchy support

### System Components

```
┌─────────────────┐
│   React Frontend │  (Port 5173)
│   Material-UI   │
└────────┬────────┘
         │ HTTP/REST
         │
┌────────▼────────┐
│  .NET 8 Web API │  (Port 7001)
│   Swagger UI    │
└────────┬────────┘
         │
┌────────▼────────┐
│  SQL Server DB  │
│  20+ Tables     │
└─────────────────┘
```

---

## Installation & Setup

### Prerequisites

Before installing the system, ensure you have:

- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **SQL Server 2019+** or SQL Server Express
- **PowerShell 7+** (for Windows script execution)
- **Git** (optional, for version control)

### Step 1: Database Setup

1. **Create the database** using SQL Server Management Studio or `sqlcmd`:

```powershell
cd OrderManagement\Database

# Create database
sqlcmd -S localhost -i 01_CreateDatabase.sql

# Create tables
sqlcmd -S localhost -d OrderManagement -i 02_CreateTables.sql

# Insert demo data
sqlcmd -S localhost -d OrderManagement -i 03_SeedData.sql
```

**Note:** Adjust the server name if using SQL Server Express:
```powershell
sqlcmd -S localhost\SQLEXPRESS -i 01_CreateDatabase.sql
```

Or with SQL Authentication:
```powershell
sqlcmd -S localhost -U sa -P YourPassword -i 01_CreateDatabase.sql
```

### Step 2: Backend Configuration

1. **Update connection string** in `Backend/OrderManagement.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=OrderManagement;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

2. **Restore dependencies**:

```powershell
cd OrderManagement\Backend\OrderManagement.API
dotnet restore
```

3. **Start the backend**:

```powershell
dotnet run
```

The backend will start on **https://localhost:7001** (check console output for actual port).

4. **Verify API** - Open Swagger UI:
   - Navigate to: `https://localhost:7001/swagger`
   - Test health endpoint: `GET /api/health`

### Step 3: Frontend Setup

1. **Install dependencies**:

```powershell
cd OrderManagement\Frontend
npm install
```

2. **Configure API URL** (if different from default):

Edit `Frontend/src/api/client.ts` and update the base URL if needed.

3. **Start development server**:

```powershell
npm run dev
```

The frontend will start on **http://localhost:5173**.

4. **Build for production**:

```powershell
npm run build
```

### Step 4: Verify Installation

1. **Backend Health Check**:
   ```http
   GET https://localhost:7001/api/health
   GET https://localhost:7001/api/health/db
   ```

2. **Test Pricing Engine**:
   ```http
   GET https://localhost:7001/api/pricing/demo/CUST-003/ITEM-5001?quantity=1
   ```

3. **Frontend Access**:
   - Open browser: `http://localhost:5173`
   - Navigate to Orders → List
   - Navigate to Pricing → Simulator

---

## Architecture

### Backend Architecture

```
OrderManagement.API/
├── Controllers/          # API endpoints
│   ├── PricingController.cs
│   ├── CustomersController.cs
│   ├── ItemsController.cs
│   ├── SalesOrdersController.cs
│   ├── AgreementsController.cs
│   ├── RecommendationsController.cs
│   └── SandboxController.cs
│
├── Services/             # Business logic
│   ├── PricingEngine.cs         # AX 2012 pricing logic
│   ├── PricingTraceService.cs   # Price calculation traces
│   ├── AgreementAnalysisService.cs
│   ├── CampaignService.cs
│   ├── PriceListService.cs
│   ├── RecommendationsService.cs
│   ├── SandboxService.cs
│   ├── PdfService.cs
│   └── TraceAuditService.cs
│
├── Models/               # Data models
│   ├── Entities.cs       # EF Core entities
│   └── TradeAgreement.cs # Trade agreement enums/models
│
├── Data/                 # Data access
│   └── OrderManagementDbContext.cs
│
├── Middleware/           # HTTP middleware
│   ├── ErrorHandlingMiddleware.cs
│   └── CorrelationIdMiddleware.cs
│
└── Cache/                # Caching abstraction
    └── ICache.cs
```

### Frontend Architecture

```
Frontend/src/
├── api/                  # API client functions
│   ├── client.ts
│   ├── customers.ts
│   ├── items.ts
│   ├── orders.ts
│   ├── pricing.ts
│   └── recommendations.ts
│
├── components/           # React components
│   ├── CustomerPicker.tsx
│   ├── ItemPicker.tsx
│   ├── PricingTracePanel.tsx
│   └── RecommendationsPanel.tsx
│
├── pages/               # Page components
│   ├── Orders/
│   │   ├── List.tsx
│   │   └── Edit.tsx
│   ├── Pricing/
│   │   └── Simulator.tsx
│   └── Admin/
│       └── Agreements/
│           └── ImportExport.tsx
│
├── router.tsx           # React Router configuration
├── theme.ts             # Material-UI theme
├── App.tsx              # Root component
└── main.tsx             # Entry point
```

### Database Schema

Key tables:
- **Customers** - Customer master data
- **Items** - Item master data
- **SalesOrders** - Order headers
- **SalesOrderLines** - Order line items
- **TradeAgreements** - Pricing rules (AX 2012 compatible)
- **CustomerGroups** - Customer groupings
- **ItemGroups** - Item groupings
- **PriceLists** - Price list master data
- **PriceListVersions** - Price list versions

---

## Features

### Order Management

#### Order Entry
- **Multi-line order entry** - Add multiple items to an order
- **Customer search** - Autocomplete customer search
- **Item search** - Search items with inventory display
- **Real-time pricing** - Automatic price calculation using AX 2012 logic
- **Order templates** - Save and reuse order templates
- **Order copying** - Duplicate existing orders

#### Order Status
- **Status workflow**: Draft → Pending → Confirmed → Processing → Completed
- **Order confirmation** - Generate PDF confirmations
- **Order cancellation** - Cancel orders with audit trail

### Pricing Engine (AX 2012 Compatible)

#### Trade Agreement Types
1. **Price (Sales)** - RelationType 0
   - Specific prices for customer/item combinations
   - Quantity breaks (volume pricing)
   - Currency conversion

2. **Line Discount (Sales)** - RelationType 1
   - Percentage discounts
   - Fixed amount discounts
   - Applied per line item

3. **Multiline Discount (Sales)** - RelationType 2
   - Based on number of order lines
   - Example: 3% discount for 5+ lines

4. **Total Discount (Sales)** - RelationType 3
   - Based on order total amount
   - Example: 2% discount for orders ≥ 1000 EUR

#### Pricing Hierarchy

The pricing engine searches in this priority order (AX 2012 standard):

1. **Table/Table** - Specific customer + specific item (highest priority)
2. **Table/Group** - Specific customer + item group
3. **Table/All** - Specific customer + all items
4. **Group/Table** - Customer group + specific item
5. **Group/Group** - Customer group + item group
6. **Group/All** - Customer group + all items
7. **All/Table** - All customers + specific item
8. **All/Group** - All customers + item group
9. **All/All** - All customers + all items (lowest priority)

#### Additional Features
- **Validity dates** - Date range validation (from/to)
- **Quantity breaks** - Volume pricing tiers
- **Currency conversion** - Multi-currency support
- **Unit conversion** - Unit of measure handling
- **Discount combination** - AX 2012 discount stacking rules

### Trade Agreement Management

- **Import/Export** - CSV import/export of trade agreements
- **Agreement Analysis** - Analyze which agreements apply
- **Recommendations** - Suggest optimal pricing strategies
- **Pricing Trace** - Detailed calculation steps
- **Audit Trail** - Track all pricing changes

### Reporting & Analytics

- **Order Confirmation PDF** - Professional order confirmations
- **Pricing Simulator** - What-if pricing scenarios
- **Dashboard** - KPIs and statistics (planned)
- **Excel Export** - Export orders to Excel (planned)

### User Management

- **Role-based access** - Admin, Sales Manager, Sales Rep
- **Audit logging** - Track all user actions
- **Multi-user support** - 40+ concurrent users

---

## API Documentation

### Base URL

- **Development**: `https://localhost:7001/api`
- **Production**: Configure in `appsettings.json`

### Authentication

Currently, the system runs **without authentication** (JWT is prepared but disabled). All endpoints are publicly accessible.

### Pricing Endpoints

#### Calculate Line Price
```http
POST /api/pricing/calculate-line-price
Content-Type: application/json

{
  "customerId": "CUST-003",
  "itemId": "ITEM-5001",
  "quantity": 10,
  "unitId": "PCS",
  "currencyCode": "EUR",
  "orderDate": "2025-01-15T00:00:00Z"
}
```

**Response:**
```json
{
  "basePrice": 849.99,
  "finalPrice": 764.99,
  "lineDiscountPercent": 10.0,
  "multilineDiscountPercent": 0.0,
  "totalDiscountPercent": 0.0,
  "appliedPriceAgreementId": "TA-123",
  "appliedLineDiscountAgreementId": "TA-456",
  "savings": 135.00,
  "calculationSteps": [
    "Customer: Weber Industries (Group: VIP)",
    "Item: Laptop 15 inch (Group: COMP)",
    "Applied Trade Agreement Price: 849.99 EUR [Table/Table]",
    "Applied Line Discount: 10.00% [Group/All]"
  ],
  "calculationTimeMs": 45
}
```

#### Pricing Demo
```http
GET /api/pricing/demo/{customerId}/{itemId}?quantity=10&unitId=PCS&currencyCode=EUR
```

#### Pricing Simulator
```http
POST /api/pricing/simulate
Content-Type: application/json

{
  "currencyCode": "EUR",
  "date": "2025-01-15T00:00:00Z",
  "a": {
    "customerId": "CUST-003",
    "itemId": "ITEM-5001",
    "quantity": 1,
    "unitId": "PCS"
  },
  "b": {
    "customerId": "CUST-001",
    "itemId": "ITEM-5001",
    "quantity": 1,
    "unitId": "PCS"
  }
}
```

#### Pricing Trace
```http
GET /api/pricing/trace/{traceId}
```

### Customer Endpoints

#### Get Customers
```http
GET /api/customers?search=weber
```

#### Get Customer Details
```http
GET /api/customers/{id}
```

#### Get Credit Status
```http
GET /api/customers/{id}/credit-status
```

### Item Endpoints

#### Get Items
```http
GET /api/items?search=laptop
```

#### Get Item Details
```http
GET /api/items/{id}
```

#### Get Inventory
```http
GET /api/items/{id}/inventory
```

### Sales Order Endpoints

#### Get Orders
```http
GET /api/salesorders?customerId=CUST-003&status=Confirmed&skip=0&take=50
```

#### Get Order Details
```http
GET /api/salesorders/{id}
```

#### Create Order
```http
POST /api/salesorders
Content-Type: application/json

{
  "customerId": "CUST-003",
  "orderDate": "2025-01-15T00:00:00Z",
  "currencyCode": "EUR",
  "lines": [
    {
      "itemId": "ITEM-5001",
      "quantity": 10,
      "unitId": "PCS"
    }
  ]
}
```

#### Confirm Order
```http
PUT /api/salesorders/{id}/confirm
```

#### Cancel Order
```http
DELETE /api/salesorders/{id}
```

#### Get Order PDF
```http
GET /api/salesorders/{id}/confirmation.pdf
```

### Trade Agreement Endpoints

#### Get Trade Agreements
```http
GET /api/agreements?customerId=CUST-003&itemId=ITEM-5001
```

#### Import Trade Agreements
```http
POST /api/agreements/import
Content-Type: multipart/form-data

file: [CSV file]
```

#### Export Trade Agreements
```http
GET /api/agreements/export?format=csv
```

### Recommendation Endpoints

#### Get Recommendations
```http
POST /api/recommendations
Content-Type: application/json

{
  "customerId": "CUST-003",
  "itemId": "ITEM-5001",
  "quantity": 10
}
```

### Sandbox Endpoints

#### Create Sandbox
```http
POST /api/sandbox
```

#### Simulate Price in Sandbox
```http
POST /api/sandbox/{sandboxId}/price
Content-Type: application/json

{
  "customerId": "CUST-003",
  "itemId": "ITEM-5001",
  "quantity": 10,
  "unitId": "PCS",
  "currencyCode": "EUR"
}
```

### System Endpoints

#### Health Check
```http
GET /api/health
```

#### Database Health
```http
GET /api/health/db
```

---

## Pricing Engine

### Overview

The Pricing Engine is the core component that replicates Microsoft Dynamics AX 2012 R3 CU13 pricing logic. It handles all trade agreement calculations following AX 2012 standards.

### How It Works

1. **Price Lookup** (RelationType 0)
   - Searches trade agreements in hierarchy order
   - Applies quantity breaks if applicable
   - Returns base price

2. **Line Discount** (RelationType 1)
   - Applies percentage or fixed discounts per line
   - Searches same hierarchy as price lookup

3. **Multiline Discount** (RelationType 2)
   - Calculates discount based on number of order lines
   - Applied to order total

4. **Total Discount** (RelationType 3)
   - Calculates discount based on order total amount
   - Applied after all line discounts

### Calculation Flow

```
1. Get Customer & Item Details
   ↓
2. Search Trade Agreements (Hierarchy)
   ↓
3. Apply Price (RelationType 0)
   ↓
4. Apply Line Discount (RelationType 1)
   ↓
5. Calculate Line Total
   ↓
6. After All Lines:
   ↓
7. Apply Multiline Discount (RelationType 2)
   ↓
8. Apply Total Discount (RelationType 3)
   ↓
9. Final Order Total
```

### Example Scenarios

#### Scenario 1: VIP Customer with Special Price

**Input:**
- Customer: CUST-003 (Weber Industries, VIP group)
- Item: ITEM-5001 (Laptop 15 inch)
- Quantity: 1

**Trade Agreements:**
- Table/Table: Price = 849.99 EUR (instead of 899.99)
- Group/All: Line Discount = 10%

**Result:**
- Base Price: 849.99 EUR
- Line Discount: 10%
- Final Price: 764.99 EUR
- Savings: 135.00 EUR

#### Scenario 2: Quantity Breaks

**Input:**
- Customer: CUST-007
- Item: ITEM-1001 (Wireless Mouse)
- Quantity: 50

**Trade Agreements:**
- Quantity 1-9: 29.99 EUR
- Quantity 10-49: 27.99 EUR
- Quantity 50-99: **25.99 EUR** ← Applied
- Quantity 100+: 23.99 EUR

**Result:**
- Base Price: 25.99 EUR (volume pricing)
- Total Savings: 200.00 EUR (4 EUR × 50 units)

#### Scenario 3: Combined Discounts

**Input:**
- Order with 6 lines
- Order total: 5,500 EUR

**Trade Agreements:**
- Line discounts: 5-10% per line
- Multiline discount: 3% for 5+ lines
- Total discount: 5% for orders ≥ 5,000 EUR

**Calculation:**
1. Apply line discounts to each line
2. Sum all line totals
3. Apply 3% multiline discount
4. Apply 5% total discount
5. Final total with all discounts

### Pricing Trace

The pricing engine provides detailed traces showing:
- Which trade agreements were applied
- Calculation steps
- Hierarchy levels used
- Discount breakdowns

**Example Trace:**
```
Customer: Weber Industries (Group: VIP)
Item: Laptop 15 inch (Group: COMP)
Quantity: 10 PCS, Date: 2025-01-15

Base Price from Item Master: 899.99 EUR
Applied Trade Agreement Price: 849.99 EUR [Table/Table, Qty >= 1]
Applied Line Discount: 10.00% [Group/All]
Final Price: 764.99 EUR
Savings: 135.00 EUR

Calculation Time: 45ms
```

---

## Frontend Guide

### Navigation

The frontend application provides the following main sections:

- **Orders** - Order list and order entry
- **Pricing** - Pricing simulator
- **Admin** - Trade agreement management

### Order Entry

1. **Navigate to Orders → List**
2. **Click "New Order"** button
3. **Select Customer** using the customer picker
4. **Add Items** using the item picker
5. **View Prices** - Prices are calculated automatically
6. **Review Pricing Trace** - Click on price to see calculation details
7. **Save Order** - Order is saved as "Draft"

### Order List

- **Filter by Customer** - Select customer from dropdown
- **Filter by Status** - Filter by order status
- **Search** - Search by order number or customer name
- **View Details** - Click on order to view/edit
- **Confirm Order** - Confirm draft orders
- **Export PDF** - Download order confirmation

### Pricing Simulator

1. **Navigate to Pricing → Simulator**
2. **Select Customer** and **Item**
3. **Enter Quantity**
4. **View Calculated Price** with detailed breakdown
5. **Compare Scenarios** - Compare two different pricing scenarios

### Trade Agreement Management

1. **Navigate to Admin → Agreements**
2. **Import Agreements** - Upload CSV file
3. **Export Agreements** - Download current agreements
4. **View Agreements** - Browse existing agreements

### Recommendations

- **View Recommendations** - Get pricing recommendations for customers
- **Apply Recommendations** - Use recommended prices in orders

---

## Configuration

### Backend Configuration

#### Connection String

Edit `Backend/OrderManagement.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=OrderManagement;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**SQL Server Express:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=OrderManagement;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**SQL Authentication:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=OrderManagement;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
  }
}
```

#### CORS Configuration

Edit `Program.cs` to allow frontend origins:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```

#### Logging

Logging is configured using Serilog. Adjust log levels in `Program.cs`:

```csharp
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()  // Change to Debug, Warning, Error
    .WriteTo.Console()
    .CreateLogger();
```

### Frontend Configuration

#### API Base URL

Edit `Frontend/src/api/client.ts`:

```typescript
const API_BASE_URL = import.meta.env.VITE_API_URL || 'https://localhost:7001';
```

Create `.env` file:
```
VITE_API_URL=https://localhost:7001
```

#### Theme Configuration

Edit `Frontend/src/theme.ts` to customize Material-UI theme:

```typescript
export const theme = createTheme({
  palette: {
    primary: {
      main: '#1976d2',  // Change primary color
    },
  },
});
```

### Environment Variables

#### Development

Create `Backend/appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=OrderManagement_Dev;..."
  }
}
```

#### Production

Use environment variables or Azure Key Vault:

```bash
# Windows
set ConnectionStrings__DefaultConnection="Server=prod-server;Database=OrderManagement;..."

# Linux/Mac
export ConnectionStrings__DefaultConnection="Server=prod-server;Database=OrderManagement;..."
```

---

## Troubleshooting

### Database Connection Issues

**Problem:** Cannot connect to database

**Solutions:**
1. Verify SQL Server is running
2. Check connection string format
3. Enable TCP/IP protocol in SQL Server Configuration Manager
4. Check firewall settings
5. Verify SQL Server authentication mode

**Test Connection:**
```powershell
sqlcmd -S localhost -d OrderManagement -Q "SELECT 1"
```

### Backend Won't Start

**Problem:** Backend fails to start

**Solutions:**
1. Check .NET SDK version: `dotnet --version` (should be 8.0+)
2. Restore packages: `dotnet restore`
3. Check port availability: `netstat -ano | findstr :7001`
4. Review logs in console output
5. Verify database exists

### Frontend Build Errors

**Problem:** Frontend build fails

**Solutions:**
1. Clear node_modules: `rm -rf node_modules` then `npm install`
2. Check Node.js version: `node --version` (should be 18+)
3. Clear npm cache: `npm cache clean --force`
4. Check TypeScript errors: `npm run build`

### Pricing Calculations Incorrect

**Problem:** Prices don't match expected values

**Solutions:**
1. Check trade agreements exist in database
2. Verify customer/item groups are correct
3. Check validity dates (from/to)
4. Review pricing trace for calculation steps
5. Verify quantity breaks match quantity

### CORS Errors

**Problem:** Frontend can't call API

**Solutions:**
1. Verify CORS is enabled in `Program.cs`
2. Check frontend URL matches CORS policy
3. Ensure API is running on HTTPS
4. Check browser console for specific CORS error

### Performance Issues

**Problem:** Slow API responses

**Solutions:**
1. Check database indexes exist
2. Enable query logging to identify slow queries
3. Review pricing engine caching
4. Consider database connection pooling
5. Check for N+1 query problems

---

## Best Practices

### Trade Agreement Management

1. **Use Hierarchy Wisely**
   - Start with specific (Table/Table)
   - Use groups for broader coverage
   - Use All/All sparingly

2. **Set Validity Dates**
   - Always set from/to dates
   - Review expired agreements regularly

3. **Quantity Breaks**
   - Define clear break points
   - Test edge cases (exact break quantities)

4. **Document Agreements**
   - Add comments/notes
   - Track agreement IDs

### Order Entry

1. **Verify Prices**
   - Always review pricing trace
   - Check for unexpected discounts

2. **Customer Selection**
   - Verify customer group
   - Check credit limits

3. **Item Selection**
   - Verify inventory availability
   - Check item groups

4. **Order Confirmation**
   - Review order totals before confirming
   - Generate PDF for records

### API Usage

1. **Use Caching**
   - Cache customer/item lookups
   - Cache pricing results when appropriate

2. **Error Handling**
   - Always handle API errors
   - Show user-friendly messages

3. **Pagination**
   - Use pagination for large lists
   - Limit page sizes

4. **Rate Limiting**
   - Implement rate limiting in production
   - Monitor API usage

### Database

1. **Indexes**
   - Index frequently queried columns
   - Index foreign keys

2. **Backups**
   - Regular database backups
   - Test restore procedures

3. **Maintenance**
   - Update statistics regularly
   - Monitor query performance

### Security

1. **Authentication**
   - Enable JWT authentication in production
   - Use secure password policies

2. **Authorization**
   - Implement role-based access control
   - Validate user permissions

3. **Data Validation**
   - Validate all inputs
   - Sanitize user inputs

4. **HTTPS**
   - Always use HTTPS in production
   - Configure SSL certificates

---

## Appendix

### Demo Data

#### Customers

| ID | Name | Group | Special Features |
|----|------|-------|------------------|
| CUST-003 | Weber Industries | VIP | Special laptop price, 10% discount on all |
| CUST-009 | Meyer Premium | VIP | 10% discount on all |
| CUST-001 | Müller GmbH | WHOLESALE | 15% on Office, 5% on Electronics |
| CUST-004 | Fischer Trading | WHOLESALE | 5% on Electronics |
| CUST-006 | Hoffmann Export | EXPORT | USD currency |

#### Items

| ID | Name | Price | Group |
|----|------|-------|-------|
| ITEM-5001 | Laptop 15 inch | 899.99 | COMP |
| ITEM-1001 | Wireless Mouse | 29.99 | ELEC |
| ITEM-2002 | Cordless Drill | 149.99 | TOOL |
| ITEM-3001 | Paper A4 | 4.99 | OFFICE |

### Trade Agreement Examples

1. **VIP Special Price**: Weber Industries gets laptop for 849.99 instead of 899.99
2. **VIP Group Discount**: All VIP customers get 10% discount on all items
3. **Quantity Breaks**: Mouse pricing: 10-49: 27.99, 50-99: 25.99, 100+: 23.99
4. **Multiline Discount**: 3% discount for 5+ order lines
5. **Total Discount**: 2% for orders ≥ 1000 EUR, 5% for orders ≥ 5000 EUR

### Common SQL Queries

#### View Trade Agreements
```sql
SELECT 
    ta.AgreementId,
    ta.RelationType,
    ta.AccountCode,
    ta.AccountRelation,
    ta.ItemCode,
    ta.ItemRelation,
    ta.DiscountPercent1,
    ta.Price,
    ta.FromDate,
    ta.ToDate
FROM TradeAgreements ta
WHERE ta.AccountRelation = 'CUST-003'
ORDER BY ta.RelationType, ta.AccountCode, ta.ItemCode;
```

#### Check Customer Groups
```sql
SELECT 
    c.CustomerId,
    c.CustomerName,
    cg.GroupName
FROM Customers c
LEFT JOIN CustomerGroups cg ON c.CustomerGroupId = cg.GroupId;
```

#### View Order Totals
```sql
SELECT 
    so.OrderNumber,
    so.OrderDate,
    c.CustomerName,
    SUM(sol.LineTotal) as TotalAmount,
    so.Status
FROM SalesOrders so
JOIN Customers c ON so.CustomerId = c.CustomerId
LEFT JOIN SalesOrderLines sol ON so.OrderId = sol.OrderId
GROUP BY so.OrderId, so.OrderNumber, so.OrderDate, c.CustomerName, so.Status
ORDER BY so.OrderDate DESC;
```

### API Client Generation

Generate C# client SDK:

```powershell
cd OrderManagement/tools
./generate-clients.ps1
```

Result: `Backend/OrderManagement.Client/Generated/ApiClient.cs`

### File Structure

```
OrderManagement/
├── README.md                    # Main documentation
├── MANUAL.md                    # This manual
├── QUICK_START.md               # Quick start guide
├── FEHLENDE_FEATURES.md         # Missing features checklist
│
├── Database/                    # SQL scripts
│   ├── 01_CreateDatabase.sql
│   ├── 02_CreateTables.sql
│   └── 03_SeedData.sql
│
├── Backend/
│   └── OrderManagement.API/    # .NET 8 Web API
│
└── Frontend/                    # React + TypeScript
    └── src/
```

### Support & Resources

- **Swagger UI**: `https://localhost:7001/swagger`
- **API Documentation**: Auto-generated from code comments
- **Database Schema**: See `Database/02_CreateTables.sql`
- **Pricing Logic**: See `Backend/Services/PricingEngine.cs`

### Version Information

- **System Version**: 1.0.0
- **.NET Version**: 8.0
- **React Version**: 18.3.1
- **AX Compatibility**: AX 2012 R3 CU13

---

**Document Version**: 1.0  
**Last Updated**: January 2025  
**Compatibility**: AX 2012 R3 CU13

