using ForecourtEPOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.Infrastructure.Data;

public class ForecourtDbContext : DbContext
{
    public ForecourtDbContext(DbContextOptions<ForecourtDbContext> options) : base(options) { }

    public DbSet<FuelGrade> FuelGrades => Set<FuelGrade>();
    public DbSet<Pump> Pumps => Set<Pump>();
    public DbSet<FuelTransaction> FuelTransactions => Set<FuelTransaction>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<ShiftReport> ShiftReports => Set<ShiftReport>();
    public DbSet<InventoryLog> InventoryLogs => Set<InventoryLog>();
    public DbSet<SiteGroup> SiteGroups => Set<SiteGroup>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FuelGrade>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
            entity.Property(e => e.UnitPricePerLitre).HasColumnType("decimal(10,4)");
        });

        modelBuilder.Entity<Pump>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.FuelGrade)
                .WithMany(fg => fg.Pumps)
                .HasForeignKey(e => e.FuelGradeId);
        });

        modelBuilder.Entity<FuelTransaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UnitPricePerLitre).HasColumnType("decimal(10,4)");
            entity.Property(e => e.VolumeLitres).HasColumnType("decimal(10,3)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10,2)");
            entity.HasOne(e => e.Pump).WithMany(p => p.Transactions).HasForeignKey(e => e.PumpId);
            entity.HasOne(e => e.FuelGrade).WithMany(fg => fg.Transactions).HasForeignKey(e => e.FuelGradeId);
            entity.HasOne(e => e.Sale).WithMany(s => s.FuelTransactions).HasForeignKey(e => e.SaleId).IsRequired(false);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ReceiptNumber).HasMaxLength(50).IsRequired();
            entity.Property(e => e.SubTotal).HasColumnType("decimal(10,2)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(10,2)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10,2)");
            entity.HasOne(e => e.ShiftReport).WithMany(sr => sr.Sales).HasForeignKey(e => e.ShiftReportId).IsRequired(false);
        });

        modelBuilder.Entity<SaleItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(10,2)");
            entity.HasOne(e => e.Sale).WithMany(s => s.Items).HasForeignKey(e => e.SaleId);
            entity.HasOne(e => e.Product).WithMany(p => p.SaleItems).HasForeignKey(e => e.ProductId);
        });

        modelBuilder.Entity<Receipt>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Sale).WithOne(s => s.Receipt).HasForeignKey<Receipt>(e => e.SaleId);
        });

        modelBuilder.Entity<ShiftReport>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TotalCashSales).HasColumnType("decimal(10,2)");
            entity.Property(e => e.TotalCardSales).HasColumnType("decimal(10,2)");
            entity.Property(e => e.TotalFuelSales).HasColumnType("decimal(10,2)");
            entity.Property(e => e.TotalProductSales).HasColumnType("decimal(10,2)");
            entity.Property(e => e.TotalVoids).HasColumnType("decimal(10,2)");
            entity.Property(e => e.OpeningFloat).HasColumnType("decimal(10,2)");
            entity.Property(e => e.ClosingFloat).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<InventoryLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Ignore(e => e.QuantityChange);
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.HasOne(e => e.Product).WithMany(p => p.InventoryLogs).HasForeignKey(e => e.ProductId);
        });

        modelBuilder.Entity<SiteGroup>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<Site>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.HasOne(e => e.SiteGroup)
                .WithMany(sg => sg.Sites)
                .HasForeignKey(e => e.SiteGroupId)
                .IsRequired(false);
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Username).IsUnique();
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.HasOne(e => e.SiteGroup)
                .WithMany(sg => sg.AreaManagers)
                .HasForeignKey(e => e.SiteGroupId)
                .IsRequired(false);
            entity.HasOne(e => e.Site)
                .WithMany(s => s.SiteOwners)
                .HasForeignKey(e => e.SiteId)
                .IsRequired(false);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FuelGrade>().HasData(
            new FuelGrade { Id = 1, Name = "Unleaded 95", Code = "UNL95", UnitPricePerLitre = 1.459m, IsActive = true },
            new FuelGrade { Id = 2, Name = "Unleaded 98", Code = "UNL98", UnitPricePerLitre = 1.589m, IsActive = true },
            new FuelGrade { Id = 3, Name = "Diesel", Code = "DSL", UnitPricePerLitre = 1.489m, IsActive = true },
            new FuelGrade { Id = 4, Name = "Premium Diesel", Code = "PDSL", UnitPricePerLitre = 1.619m, IsActive = true }
        );

        modelBuilder.Entity<Pump>().HasData(
            new Pump { Id = 1, PumpNumber = 1, FuelGradeId = 1, Status = Domain.Enums.PumpStatus.Available, Description = "Pump 1 - Unleaded 95" },
            new Pump { Id = 2, PumpNumber = 2, FuelGradeId = 1, Status = Domain.Enums.PumpStatus.Available, Description = "Pump 2 - Unleaded 95" },
            new Pump { Id = 3, PumpNumber = 3, FuelGradeId = 3, Status = Domain.Enums.PumpStatus.Available, Description = "Pump 3 - Diesel" },
            new Pump { Id = 4, PumpNumber = 4, FuelGradeId = 3, Status = Domain.Enums.PumpStatus.Available, Description = "Pump 4 - Diesel" },
            new Pump { Id = 5, PumpNumber = 5, FuelGradeId = 2, Status = Domain.Enums.PumpStatus.Available, Description = "Pump 5 - Unleaded 98" },
            new Pump { Id = 6, PumpNumber = 6, FuelGradeId = 4, Status = Domain.Enums.PumpStatus.Available, Description = "Pump 6 - Premium Diesel" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Red Bull Energy Drink 250ml", Barcode = "9002490100070", Category = "Drinks", UnitPrice = 1.99m, StockQuantity = 50, IsActive = true },
            new Product { Id = 2, Name = "Coca-Cola 500ml", Barcode = "5449000000996", Category = "Drinks", UnitPrice = 1.49m, StockQuantity = 100, IsActive = true },
            new Product { Id = 3, Name = "Meal Deal Sandwich + Crisps + Drink", Barcode = "MD001", Category = "Food", UnitPrice = 4.99m, StockQuantity = 30, IsActive = true },
            new Product { Id = 4, Name = "Engine Oil 5W-30 1L", Barcode = "OIL5W30", Category = "Automotive", UnitPrice = 9.99m, StockQuantity = 20, IsActive = true },
            new Product { Id = 5, Name = "Car Air Freshener", Barcode = "CAF001", Category = "Automotive", UnitPrice = 2.49m, StockQuantity = 40, IsActive = true },
            new Product { Id = 6, Name = "Chocolate Bar Kit Kat", Barcode = "7613034626844", Category = "Confectionery", UnitPrice = 0.89m, StockQuantity = 80, IsActive = true }
        );

        modelBuilder.Entity<SiteGroup>().HasData(
            new SiteGroup { Id = 1, Name = "North" },
            new SiteGroup { Id = 2, Name = "South" },
            new SiteGroup { Id = 3, Name = "East" },
            new SiteGroup { Id = 4, Name = "West" }
        );

        modelBuilder.Entity<Site>().HasData(
            new Site { Id = 1, Name = "Manchester Central", Address = "1 Main Street, Manchester", SiteGroupId = 1 },
            new Site { Id = 2, Name = "Leeds Headingley", Address = "25 High Road, Leeds", SiteGroupId = 1 },
            new Site { Id = 3, Name = "Birmingham Broad Street", Address = "10 Broad Street, Birmingham", SiteGroupId = 2 },
            new Site { Id = 4, Name = "Southampton Docks", Address = "5 Ocean Way, Southampton", SiteGroupId = 2 },
            new Site { Id = 5, Name = "London Canary Wharf", Address = "30 Canary Wharf, London", SiteGroupId = 3 },
            new Site { Id = 6, Name = "Norwich City", Address = "14 Castle Meadow, Norwich", SiteGroupId = 3 },
            new Site { Id = 7, Name = "Bristol Harbourside", Address = "8 Harbourside, Bristol", SiteGroupId = 4 },
            new Site { Id = 8, Name = "Cardiff Bay", Address = "22 Bay Road, Cardiff", SiteGroupId = 4 }
        );
    }
}
