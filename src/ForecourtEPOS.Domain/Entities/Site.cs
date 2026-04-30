namespace ForecourtEPOS.Domain.Entities;

public class Site
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }

    public int? SiteGroupId { get; set; }
    public SiteGroup? SiteGroup { get; set; }

    public ICollection<AppUser> SiteOwners { get; set; } = new List<AppUser>();
}
