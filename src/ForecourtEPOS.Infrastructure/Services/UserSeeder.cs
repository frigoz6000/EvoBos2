using ForecourtEPOS.Domain.Entities;
using ForecourtEPOS.Domain.Enums;
using ForecourtEPOS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.Infrastructure.Services;

public static class UserSeeder
{
    public static async Task SeedAsync(ForecourtDbContext db)
    {
        if (await db.AppUsers.AnyAsync()) return;

        var users = new[]
        {
            new AppUser
            {
                Username = "owner",
                PasswordHash = PasswordHelper.Hash("Owner123!"),
                Role = UserRole.Owner,
                SiteGroupId = null,
                SiteId = null
            },
            new AppUser
            {
                Username = "areamanager",
                PasswordHash = PasswordHelper.Hash("Area123!"),
                Role = UserRole.AreaManager,
                SiteGroupId = 1,  // North Region
                SiteId = null
            },
            new AppUser
            {
                Username = "siteowner",
                PasswordHash = PasswordHelper.Hash("Site123!"),
                Role = UserRole.SiteOwner,
                SiteGroupId = null,
                SiteId = 1  // Site Alpha
            }
        };

        db.AppUsers.AddRange(users);
        await db.SaveChangesAsync();
    }
}
