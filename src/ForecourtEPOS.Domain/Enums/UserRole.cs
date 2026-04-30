namespace ForecourtEPOS.Domain.Enums;

public enum UserRole
{
    Owner = 0,       // Master user — sees all sites
    AreaManager = 1, // Sees all sites within their SiteGroup
    SiteOwner = 2    // Sees only their assigned site
}
