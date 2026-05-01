using System;
using System.Collections.Generic;
using ForecourtEPOS.Infrastructure.Data.EvoBos2;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.Infrastructure.Data;

public partial class EvoBos2DbContext : DbContext
{
    public EvoBos2DbContext(DbContextOptions<EvoBos2DbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<DashboardDailySummary> DashboardDailySummaries { get; set; }

    public virtual DbSet<EvoBos2SiteGroup> SiteGroups { get; set; }

    public virtual DbSet<EvoBos2Site> Sites { get; set; }

    public virtual DbSet<SalesByItem> SalesByItems { get; set; }

    public virtual DbSet<SalesTransaction> SalesTransactions { get; set; }

    public virtual DbSet<SalesTransactionLine> SalesTransactionLines { get; set; }

    public virtual DbSet<SalesTransactionPayment> SalesTransactionPayments { get; set; }

    public virtual DbSet<StockBarcode> StockBarcodes { get; set; }

    public virtual DbSet<StockDepartment> StockDepartments { get; set; }

    public virtual DbSet<StockDepartmentGrouping> StockDepartmentGroupings { get; set; }

    public virtual DbSet<StockItem> StockItems { get; set; }

    public virtual DbSet<StockMovement> StockMovements { get; set; }

    public virtual DbSet<StockSupplierItem> StockSupplierItems { get; set; }

    public virtual DbSet<Time> Times { get; set; }

    public virtual DbSet<TimePeriod> TimePeriods { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EvoBos2SiteGroup>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("SiteGroups");
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired().IsUnicode(true);
        });

        modelBuilder.Entity<EvoBos2Site>(entity =>
        {
            entity.HasKey(e => e.SiteId);
            entity.ToTable("Sites");
            entity.Property(e => e.SiteId).HasColumnName("SiteId").HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.SiteName).HasColumnName("SiteName").HasMaxLength(200).IsUnicode(false);
            entity.Property(e => e.Address1).HasColumnName("Address1").HasMaxLength(200).IsUnicode(false);
            entity.Property(e => e.City).HasColumnName("City").HasMaxLength(100).IsUnicode(false);
            entity.Property(e => e.SiteGroupId).HasColumnName("SiteGroupId");
        });

        modelBuilder.Entity<DashboardDailySummary>(entity =>
        {
            entity.HasKey(e => new { e.Date, e.DepartmentId, e.SiteId });
            entity.ToTable("DashboardDailySummary");
            entity.Property(e => e.DepartmentId).HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.DepartmentDescription).HasMaxLength(100).IsUnicode(false);
            entity.Property(e => e.SaleIncTaxTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SiteId).HasMaxLength(50).IsUnicode(false).HasDefaultValue("1001");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64B8A36DC985");

            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SalesByItem>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SalesByItem");

            entity.HasIndex(e => new { e.DateId, e.CompanyId, e.StoreId }, "IX_SalesByItem_DateId");

            entity.HasIndex(e => new { e.PeriodId, e.CompanyId, e.StoreId }, "IX_SalesByItem_PeriodId");

            entity.Property(e => e.ItemId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MarkedDownQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MarkedDownValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PromotionCount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PromotionValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaleCost).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SaleExTaxAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaleIncTaxAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaleQuantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaleTaxAmount).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<SalesTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__SalesTra__55433A6BF9823C76");

            entity.HasIndex(e => e.BusinessDay, "IX_SalesTransactions");

            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StoreId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.WorkStationId)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Period).WithMany(p => p.SalesTransactions)
                .HasForeignKey(d => d.PeriodId)
                .HasConstraintName("FK_SalesTransactions_TimePeriods");
        });

        modelBuilder.Entity<SalesTransactionLine>(entity =>
        {
            entity.HasKey(e => new { e.CompanyId, e.StoreId, e.BusinessDay, e.WorkStationId, e.SequenceNumber, e.TransactionLineNumber });

            entity.HasIndex(e => e.TransactionId, "IX_TransId");

            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StoreId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.WorkStationId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ApacsCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Barcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DepartmentId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.QuantitySold).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RetailPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaleExTaxAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaleIncTaxAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SaleTaxAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TaxCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UnitCost).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Transaction).WithMany(p => p.SalesTransactionLines)
                .HasForeignKey(d => d.TransactionId)
                .HasConstraintName("FK_SalesTransactionLines_SalesTransactions");
        });

        modelBuilder.Entity<SalesTransactionPayment>(entity =>
        {
            entity.HasKey(e => new { e.CompanyId, e.StoreId, e.BusinessDay, e.WorkStationId, e.SequenceNumber, e.TransactionLineNumber });

            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StoreId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.WorkStationId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PaymentAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TenderDescription)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TenderId)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Transaction).WithMany(p => p.SalesTransactionPayments)
                .HasForeignKey(d => d.TransactionId)
                .HasConstraintName("FK_SalesTransactionPayments_SalesTransactions");
        });

        modelBuilder.Entity<StockBarcode>(entity =>
        {
            entity.Property(e => e.Barcode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.BarcodeDesc)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CompUnit)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ItemId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NetUnit)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RetailFactor).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RetailPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Rrp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("RRP");
        });

        modelBuilder.Entity<StockDepartment>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__StockDep__B2079BED582243BA");

            entity.Property(e => e.DepartmentId)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ApacsCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DepartmentDescription)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StockDepartmentGrouping>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("StockDepartmentGrouping");

            entity.Property(e => e.DepartmentIdInto)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DepartmentIdOf)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StockItem>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.ItemId, "IX_StockItems").IsUnique();

            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DepartmentId)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ExtraDescription)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ItemDescription)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ItemId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Margin).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Retail).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Rrp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("RRP");
            entity.Property(e => e.UnitCost).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.Property(e => e.AdjustInCost).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.AdjustInQty).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.AdjustInRetail).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.AdjustOutCost).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.AdjustOutQty).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.AdjustOutRetail).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.ClosingCost).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.ClosingQty).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.ClosingRetail).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.ItemId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OpeningCost).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.OpeningQty).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.OpeningRetail).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.PosReturnsCost).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.PosReturnsQty).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.PosReturnsRetail).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.PosSalesCost).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.PosSalesQty).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.PosSalesRetail).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.StockCheckCost).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.StockCheckQty).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.StockCheckRetail).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SupplierDeliveryCost).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SupplierDeliveryQty).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SupplierDeliveryRetail).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SupplierReturnCost).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SupplierReturnQty).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SupplierReturnRetail).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.WasteCost).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.WasteQty).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.WasteRetail).HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<StockSupplierItem>(entity =>
        {
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ItemId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PackCost).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PackSize).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PromCost).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PromEndDate).HasColumnType("datetime");
            entity.Property(e => e.PromPackSize).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PromStartDate).HasColumnType("datetime");
            entity.Property(e => e.PromUnitCost).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitCost).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Time>(entity =>
        {
            entity.HasKey(e => e.DateId).HasName("PK__Time__A426F2534DACF22C");

            entity.ToTable("Time");

            entity.Property(e => e.DateId).HasColumnName("DateID");
            entity.Property(e => e.YearMonth).HasComputedColumnSql("([Year]*(100)+[Month])", false);
        });

        modelBuilder.Entity<TimePeriod>(entity =>
        {
            entity.HasKey(e => e.PeriodId).HasName("PK__TimePeri__E521BB36AD638D16");

            entity.Property(e => e.PeriodId)
                .ValueGeneratedNever()
                .HasColumnName("PeriodID");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
