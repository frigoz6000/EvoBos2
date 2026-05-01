namespace ForecourtEPOS.Infrastructure.Data.EvoBos2;

public class EvoBos2Site
{
    public string SiteId { get; set; } = null!;
    public string? SiteName { get; set; }
    public string? Address1 { get; set; }
    public string? City { get; set; }
    public int? SiteGroupId { get; set; }
}
