namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public class DashboardDailySummary
{
    public DateOnly Date { get; set; }

    public int Week { get; set; }

    public int Month { get; set; }

    public int Year { get; set; }

    public string DepartmentId { get; set; } = null!;

    public string DepartmentDescription { get; set; } = null!;

    public bool IsFuel { get; set; }

    public decimal SaleIncTaxTotal { get; set; }

    public int LineCount { get; set; }

    /// <summary>
    /// Matches Sites.SiteId (and SalesTransactionLines.StoreId) — identifies which site this row belongs to.
    /// </summary>
    public string SiteId { get; set; } = "1001";
}
