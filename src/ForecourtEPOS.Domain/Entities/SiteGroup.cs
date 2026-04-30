namespace ForecourtEPOS.Domain.Entities;

public class SiteGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Site> Sites { get; set; } = new List<Site>();
    public ICollection<AppUser> AreaManagers { get; set; } = new List<AppUser>();
}
