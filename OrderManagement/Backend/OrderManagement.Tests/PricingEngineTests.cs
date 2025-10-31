using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Data;
using OrderManagement.API.Models;
using OrderManagement.API.Services;
using Xunit;

namespace OrderManagement.Tests;

public class PricingEngineTests
{
    private OrderManagementDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<OrderManagementDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new OrderManagementDbContext(options);

        db.Customers.Add(new Customer { CustomerId = "CUST-001", CustomerName = "Testkunde", CustomerGroupId = "VIP" });
        db.Items.Add(new Item { ItemId = "ITEM-001", ItemName = "Artikel A", ItemGroupId = "ELEC", SalesPrice = 100m, CostPrice = 50m, SalesUnitId = "PCS" });

        // Price: Table/Table 90.00
        db.TradeAgreements.Add(new TradeAgreement
        {
            RelationType = RelationType.PriceSales,
            AccountCode = AccountCode.Table,
            AccountRelation = "CUST-001",
            ItemCode = ItemCode.Table,
            ItemRelation = "ITEM-001",
            FromQty = 1,
            CurrencyCode = "EUR",
            Amount = 90m,
            FromDate = DateTime.Today.AddDays(-1)
        });

        // Line discount: Group/All 10%
        db.TradeAgreements.Add(new TradeAgreement
        {
            RelationType = RelationType.LineDiscSales,
            AccountCode = AccountCode.Group,
            AccountRelation = "VIP",
            ItemCode = ItemCode.All,
            FromQty = 1,
            CurrencyCode = "EUR",
            DiscountPercent1 = 10m,
            FromDate = DateTime.Today.AddDays(-1)
        });

        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task Calculates_BasePrice_From_TradeAgreement()
    {
        using var db = CreateDb();
        var engine = new PricingEngine(db);

        var res = await engine.CalculateLinePrice("CUST-001", "ITEM-001", 1, "PCS", "EUR", DateTime.Today);

        Assert.Equal(90m, res.BasePrice);
    }

    [Fact]
    public async Task Applies_Line_Discount_Percent()
    {
        using var db = CreateDb();
        var engine = new PricingEngine(db);

        var res = await engine.CalculateLinePrice("CUST-001", "ITEM-001", 2, "PCS", "EUR", DateTime.Today);

        Assert.Equal(90m, res.BasePrice);
        Assert.Equal(10m, res.LineDiscountPercent);
        Assert.Equal(81m, res.FinalPrice); // 10% off 90
    }
}


