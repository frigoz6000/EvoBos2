using ForecourtEPOS.Domain.Enums;

namespace ForecourtEPOS.Domain.Entities;

public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    // For AreaManager — which group of sites they can see
    public int? SiteGroupId { get; set; }
    public SiteGroup? SiteGroup { get; set; }

    // For SiteOwner — which single site they can see
    public int? SiteId { get; set; }
    public Site? Site { get; set; }
}
