using MarshServiceRequest.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MarshServiceRequest.DAL.Data;

public class HelpDeskDbContext(DbContextOptions<HelpDeskDbContext> options) : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>().HasKey(x => x.UserName);
        modelBuilder.Entity<User>().Property(x => x.UserName).HasMaxLength(20);
        modelBuilder.Entity<User>().Ignore(x => x.Password);
        modelBuilder.Entity<Role>().HasIndex(x => x.RoleName).IsUnique();
        modelBuilder.Entity<ServiceRequest>().HasOne(x => x.RaisedByUser)
            .WithMany(x => x.ServiceRequests).HasForeignKey(x => x.RaisedBy)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ServiceRequest>().HasOne(x => x.Status)
            .WithMany(x => x.ServiceRequests).HasForeignKey(x => x.ReqStatus)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class HelpDeskDbContextFactory : IDesignTimeDbContextFactory<HelpDeskDbContext>
{
    public HelpDeskDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<HelpDeskDbContext>()
            .UseSqlite("Data Source=Database/ServiceDeskDB.db")
            .Options;
        return new HelpDeskDbContext(options);
    }
}
