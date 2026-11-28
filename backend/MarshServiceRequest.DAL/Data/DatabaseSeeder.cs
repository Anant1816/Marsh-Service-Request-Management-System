using MarshServiceRequest.DAL.Models;
using MarshServiceRequest.DAL.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MarshServiceRequest.DAL.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<HelpDeskDbContext>();
        var hasher = services.GetRequiredService<IPasswordHasher>();

        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(new Role { RoleId = 1, RoleName = "Admin" }, new Role { RoleId = 2, RoleName = "User" });
            await db.SaveChangesAsync();
        }
        if (!await db.Statuses.AnyAsync())
        {
            db.Statuses.AddRange(new Status { StatusId = 1, Description = "New" }, new Status { StatusId = 2, Description = "Closed" });
            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync(x => x.UserName == "admin"))
        {
            db.Users.Add(new User { UserName = "admin", PasswordHash = hasher.HashPassword("Admin@12345"), CreatedOn = DateTime.Now, RoleId = 1 });
        }
        if (!await db.Users.AnyAsync(x => x.UserName == "rahul"))
        {
            db.Users.Add(new User { UserName = "rahul", PasswordHash = hasher.HashPassword("Rahul@12345"), CreatedOn = DateTime.Now, RoleId = 2 });
        }
        await db.SaveChangesAsync();

        if (!await db.ServiceRequests.AnyAsync())
        {
            db.ServiceRequests.AddRange(
                new ServiceRequest { Description = "ID Card", Details = "Need a new ID card", RaisedBy = "rahul", RaisedOn = DateTime.Now.AddDays(-2), ReqStatus = 1, Justification = "Seeded sample request" },
                new ServiceRequest { Description = "Can't Install SQL", Details = "SQL installation gives a setup error", RaisedBy = "rahul", RaisedOn = DateTime.Now.AddDays(-1), ReqStatus = 2, Justification = "Seeded sample request" },
                new ServiceRequest { Description = "Access Rights", Details = "Need access to the shared drive", RaisedBy = "rahul", RaisedOn = DateTime.Now, ReqStatus = 1, Justification = "Seeded sample request" });
            await db.SaveChangesAsync();
        }
    }
}
