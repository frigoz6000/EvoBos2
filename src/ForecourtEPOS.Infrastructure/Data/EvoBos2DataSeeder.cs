using ForecourtEPOS.Infrastructure.Data.EvoBos2;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.Infrastructure.Data;

public static class EvoBos2DataSeeder
{
    public static async Task SeedAsync(EvoBos2DbContext db)
    {
        await EnsureSiteTablesAsync(db);
        await EnsureDashboardSummaryTableAsync(db);
        await RefreshDashboardSummaryAsync(db);
        await MoveDataForwardIfNeededAsync(db);

        var items = await db.StockItems.ToListAsync();
        if (!items.Any()) return;

        var existingBarcodeItemIds = (await db.StockBarcodes
            .Where(b => b.ItemId != null)
            .Select(b => b.ItemId!)
            .ToListAsync()).ToHashSet();

        var existingSupplierItemIds = (await db.StockSupplierItems
            .Where(s => s.ItemId != null)
            .Select(s => s.ItemId!)
            .ToListAsync()).ToHashSet();

        var barcodesToAdd = new List<StockBarcode>();
        var supplierItemsToAdd = new List<StockSupplierItem>();

        foreach (var item in items)
        {
            if (!existingBarcodeItemIds.Contains(item.ItemId))
            {
                barcodesToAdd.Add(new StockBarcode
                {
                    ItemId = item.ItemId,
                    Barcode = GenerateBarcode(item.ItemId),
                    BarcodeDesc = item.ItemDescription,
                    RetailPrice = item.Retail,
                    Rrp = item.Rrp,
                    NetSize = 1,
                    NetUnit = "EA",
                    CompSize = 1,
                    CompUnit = "EA",
                    RetailFactor = 1,
                    CreatedDate = DateTime.Now,
                });
            }

            if (!existingSupplierItemIds.Contains(item.ItemId))
            {
                supplierItemsToAdd.Add(new StockSupplierItem
                {
                    ItemId = item.ItemId,
                    SupplierId = 1,
                    ProductCode = item.ItemId,
                    PackCost = item.UnitCost,
                    PackSize = 1,
                    UnitCost = item.UnitCost,
                    PromotionFlag = false,
                    CreatedDate = DateTime.Now,
                });
            }
        }

        if (barcodesToAdd.Any())
        {
            db.StockBarcodes.AddRange(barcodesToAdd);
        }

        if (supplierItemsToAdd.Any())
        {
            db.StockSupplierItems.AddRange(supplierItemsToAdd);
        }

        if (barcodesToAdd.Any() || supplierItemsToAdd.Any())
        {
            await db.SaveChangesAsync();
        }
    }

    public static async Task EnsureSiteTablesAsync(EvoBos2DbContext db)
    {
        // Ensure SiteGroups table exists and is seeded
        await db.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'SiteGroups')
            BEGIN
                CREATE TABLE SiteGroups (
                    Id      INT             NOT NULL IDENTITY(1,1),
                    Name    NVARCHAR(200)   NOT NULL,
                    CONSTRAINT PK_SiteGroups PRIMARY KEY (Id)
                );
            END");

        await db.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT 1 FROM SiteGroups)
            BEGIN
                SET IDENTITY_INSERT SiteGroups ON;
                INSERT INTO SiteGroups (Id, Name) VALUES (1,'North'),(2,'South'),(3,'East'),(4,'West');
                SET IDENTITY_INSERT SiteGroups OFF;
            END");

        // Add SiteGroupId column to the existing Sites table if it doesn't exist.
        // Each DDL statement runs separately to avoid SQL Server parse-time column resolution errors.
        var hasSiteGroupId = await db.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (
                SELECT 1 FROM sys.columns
                WHERE object_id = OBJECT_ID('Sites') AND name = 'SiteGroupId'
            )
            BEGIN
                ALTER TABLE Sites ADD SiteGroupId INT NULL
                    CONSTRAINT FK_Sites_SiteGroups FOREIGN KEY REFERENCES SiteGroups(Id);
            END
            SELECT 0;");

        await db.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('Sites') AND name = 'IX_Sites_SiteGroupId')
                AND EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Sites') AND name = 'SiteGroupId')
            BEGIN
                EXEC('CREATE INDEX IX_Sites_SiteGroupId ON Sites (SiteGroupId)');
            END
            SELECT 0;");

        // Randomly assign any unassigned sites across the 4 groups
        await db.Database.ExecuteSqlRawAsync(@"
            UPDATE Sites
            SET SiteGroupId = (ABS(CHECKSUM(NEWID())) % 4) + 1
            WHERE SiteGroupId IS NULL;");
    }

    public static async Task EnsureDashboardSummaryTableAsync(EvoBos2DbContext db)
    {
        await db.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'DashboardDailySummary')
            BEGIN
                CREATE TABLE DashboardDailySummary (
                    Date            DATE            NOT NULL,
                    Week            INT             NOT NULL,
                    Month           INT             NOT NULL,
                    Year            INT             NOT NULL,
                    DepartmentId    VARCHAR(50)     NOT NULL,
                    DepartmentDescription VARCHAR(100) NOT NULL,
                    IsFuel          BIT             NOT NULL,
                    SaleIncTaxTotal DECIMAL(18, 2)  NOT NULL,
                    LineCount       INT             NOT NULL,
                    SiteId          INT             NOT NULL DEFAULT 1,
                    CONSTRAINT PK_DashboardDailySummary PRIMARY KEY (Date, DepartmentId, SiteId)
                );
                CREATE INDEX IX_DashboardDailySummary_Date ON DashboardDailySummary (Date);
            END
            ELSE
            BEGIN
                -- Add SiteId column if it doesn't exist yet (schema migration)
                IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('DashboardDailySummary') AND name = 'SiteId')
                BEGIN
                    -- Drop old PK before altering
                    ALTER TABLE DashboardDailySummary DROP CONSTRAINT PK_DashboardDailySummary;
                    ALTER TABLE DashboardDailySummary ADD SiteId INT NOT NULL DEFAULT 1;
                    ALTER TABLE DashboardDailySummary ADD CONSTRAINT PK_DashboardDailySummary PRIMARY KEY (Date, DepartmentId, SiteId);
                END
            END");
    }

    public static async Task RefreshDashboardSummaryAsync(EvoBos2DbContext db, int siteId = 1)
    {
        await db.Database.ExecuteSqlAsync($@"
            DELETE FROM DashboardDailySummary WHERE SiteId = {siteId};

            INSERT INTO DashboardDailySummary
                (Date, Week, Month, Year, DepartmentId, DepartmentDescription, IsFuel, SaleIncTaxTotal, LineCount, SiteId)
            SELECT
                stl.BusinessDay         AS Date,
                t.Week,
                t.Month,
                t.Year,
                stl.DepartmentId,
                sd.DepartmentDescription,
                ISNULL(sd.Fuel, 0)      AS IsFuel,
                SUM(ISNULL(stl.SaleIncTaxAmount, 0)) AS SaleIncTaxTotal,
                COUNT(*)                AS LineCount,
                {siteId}                AS SiteId
            FROM SalesTransactionLines stl
            INNER JOIN StockDepartments sd ON stl.DepartmentId = sd.DepartmentId
            INNER JOIN Time t ON t.Date = stl.BusinessDay
            WHERE stl.DepartmentId IS NOT NULL
            GROUP BY stl.BusinessDay, t.Week, t.Month, t.Year,
                     stl.DepartmentId, sd.DepartmentDescription, sd.Fuel;");
    }

    /// <summary>
    /// Copies the most recent 7 days of summary data and shifts the dates to the last 7 days
    /// from today, so the dashboard always has data to display.
    /// Safe to call unconditionally — skips if data already exists for the current 7-day window.
    /// </summary>
    public static async Task MoveDataForwardIfNeededAsync(EvoBos2DbContext db)
    {
        await db.Database.ExecuteSqlRawAsync(@"
            DECLARE @Today  DATE = CAST(GETDATE() AS DATE)
            DECLARE @MaxDate DATE = (SELECT MAX(Date) FROM DashboardDailySummary)

            -- Nothing to do if table is empty
            IF @MaxDate IS NULL RETURN

            -- Already have data within the last 7 days — no action needed
            IF EXISTS (
                SELECT 1 FROM DashboardDailySummary
                WHERE Date >= DATEADD(DAY, -6, @Today)
            ) RETURN

            DECLARE @DayOffset  INT  = DATEDIFF(DAY, @MaxDate, @Today)
            DECLARE @SourceFrom DATE = DATEADD(DAY, -6, @MaxDate)

            -- Remove any stale rows that would conflict on the target date range
            DELETE FROM DashboardDailySummary
            WHERE Date BETWEEN DATEADD(DAY, -6, @Today) AND @Today

            -- Shift the most recent 7 days of data to the current window
            INSERT INTO DashboardDailySummary
                (Date, Week, Month, Year, DepartmentId, DepartmentDescription, IsFuel, SaleIncTaxTotal, LineCount, SiteId)
            SELECT
                DATEADD(DAY, @DayOffset, Date)                      AS Date,
                DATEPART(WEEK,  DATEADD(DAY, @DayOffset, Date))     AS Week,
                DATEPART(MONTH, DATEADD(DAY, @DayOffset, Date))     AS Month,
                DATEPART(YEAR,  DATEADD(DAY, @DayOffset, Date))     AS Year,
                DepartmentId,
                DepartmentDescription,
                IsFuel,
                SaleIncTaxTotal,
                LineCount,
                SiteId
            FROM DashboardDailySummary
            WHERE Date BETWEEN @SourceFrom AND @MaxDate;");
    }

    private static string GenerateBarcode(string itemId)
    {
        // Produce a simple 13-digit EAN-13-style barcode derived from itemId
        var digits = new string(itemId.Where(char.IsDigit).ToArray()).PadLeft(12, '0');
        if (digits.Length > 12) digits = digits[^12..];
        var checkDigit = CalculateEan13CheckDigit(digits);
        return digits + checkDigit;
    }

    private static char CalculateEan13CheckDigit(string digits12)
    {
        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int d = digits12[i] - '0';
            sum += (i % 2 == 0) ? d : d * 3;
        }
        int check = (10 - (sum % 10)) % 10;
        return (char)('0' + check);
    }
}
