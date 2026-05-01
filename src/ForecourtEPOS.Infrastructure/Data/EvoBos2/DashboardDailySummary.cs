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
    /// References ForecourtDbContext.Sites.Id. Defaults to 1 (primary site).
    /// </summary>
    public int SiteId { get; set; } = 1;
}
