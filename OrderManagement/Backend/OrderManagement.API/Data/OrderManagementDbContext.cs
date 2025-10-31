using Microsoft.EntityFrameworkCore;
using OrderManagement.API.Models;

namespace OrderManagement.API.Data;

public class OrderManagementDbContext : DbContext
{
    public OrderManagementDbContext(DbContextOptions<OrderManagementDbContext> options)
        : base(options)
    {
    }

    // Master Data
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerGroup> CustomerGroups => Set<CustomerGroup>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<ItemGroup> ItemGroups => Set<ItemGroup>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<InventoryOnHand> InventoryOnHand => Set<InventoryOnHand>();

    // Trade Agreements (Pricing)
    public DbSet<TradeAgreement> TradeAgreements => Set<TradeAgreement>();

    // Sales Orders
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<SalesOrderLine> SalesOrderLines => Set<SalesOrderLine>();

    // User Management
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    // Audit
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // Number Sequences
    public DbSet<NumberSequence> NumberSequences => Set<NumberSequence>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure TradeAgreement
        modelBuilder.Entity<TradeAgreement>(entity =>
        {
            entity.ToTable("TradeAgreements");
            entity.HasKey(e => e.TradeAgreementId);
            entity.Property(e => e.Amount).HasColumnType("decimal(18,4)");
            entity.Property(e => e.DiscountPercent1).HasColumnType("decimal(18,4)");
            entity.Property(e => e.DiscountPercent2).HasColumnType("decimal(18,4)");
            entity.Property(e => e.FromQty).HasColumnType("decimal(18,4)");
            entity.Property(e => e.ToQty).HasColumnType("decimal(18,4)");
        });

        // Configure Customer
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(e => e.CustomerId);
            entity.Property(e => e.CustomerId).HasMaxLength(20);
            entity.Property(e => e.CustomerName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.CreditLimit).HasColumnType("decimal(18,2)");
        });

        // Configure Item
        modelBuilder.Entity<Item>(entity =>
        {
            entity.ToTable("Items");
            entity.HasKey(e => e.ItemId);
            entity.Property(e => e.ItemId).HasMaxLength(20);
            entity.Property(e => e.ItemName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.SalesPrice).HasColumnType("decimal(18,4)");
            entity.Property(e => e.CostPrice).HasColumnType("decimal(18,4)");
        });

        // Configure SalesOrder
        modelBuilder.Entity<SalesOrder>(entity =>
        {
            entity.ToTable("SalesOrders");
            entity.HasKey(e => e.SalesOrderId);
            entity.Property(e => e.OrderNumber).HasMaxLength(20).IsRequired();
            entity.Property(e => e.SubTotal).HasColumnType("decimal(18,4)");
            entity.Property(e => e.LineDiscountTotal).HasColumnType("decimal(18,4)");
            entity.Property(e => e.MultiLineDiscountTotal).HasColumnType("decimal(18,4)");
            entity.Property(e => e.EndDiscountTotal).HasColumnType("decimal(18,4)");
            entity.Property(e => e.TaxTotal).HasColumnType("decimal(18,4)");
            entity.Property(e => e.Total).HasColumnType("decimal(18,4)");
            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,6)");

            entity.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure SalesOrderLine
        modelBuilder.Entity<SalesOrderLine>(entity =>
        {
            entity.ToTable("SalesOrderLines");
            entity.HasKey(e => e.SalesOrderLineId);
            entity.Property(e => e.Quantity).HasColumnType("decimal(18,4)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,4)");
            entity.Property(e => e.BasePrice).HasColumnType("decimal(18,4)");
            entity.Property(e => e.LineDiscountPercent).HasColumnType("decimal(18,4)");
            entity.Property(e => e.LineDiscountAmount).HasColumnType("decimal(18,4)");
            entity.Property(e => e.MultiLineDiscountPercent).HasColumnType("decimal(18,4)");
            entity.Property(e => e.MultiLineDiscountAmount).HasColumnType("decimal(18,4)");
            entity.Property(e => e.TaxPercent).HasColumnType("decimal(18,4)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(18,4)");

            // Computed columns - map but don't set
            entity.Property(e => e.NetAmount).HasColumnType("decimal(18,4)").ValueGeneratedOnAddOrUpdate();
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,4)").ValueGeneratedOnAddOrUpdate();

            entity.HasOne<SalesOrder>()
                .WithMany(so => so.Lines)
                .HasForeignKey(e => e.SalesOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure User
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.Username).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Configure UserRole (many-to-many)
        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("UserRoles");
            entity.HasKey(e => e.UserRoleId);

            entity.HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId);

            entity.HasOne(ur => ur.Role)
                .WithMany()
                .HasForeignKey(ur => ur.RoleId);
        });
    }
}
