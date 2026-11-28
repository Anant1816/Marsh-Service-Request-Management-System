using MarshServiceRequest.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarshServiceRequest.DAL.Migrations;

[DbContext(typeof(HelpDeskDbContext))]
[Migration("202611240001_InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "9.0.9");

        modelBuilder.Entity("MarshServiceRequest.DAL.Models.Role", b =>
        {
            b.Property<int>("RoleId").ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            b.Property<string>("RoleName").IsRequired().HasMaxLength(35).HasColumnType("TEXT");
            b.HasKey("RoleId"); b.HasIndex("RoleName").IsUnique(); b.ToTable("Roles");
        });
        modelBuilder.Entity("MarshServiceRequest.DAL.Models.Status", b =>
        {
            b.Property<int>("StatusId").ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            b.Property<string>("Description").IsRequired().HasMaxLength(50).HasColumnType("TEXT");
            b.HasKey("StatusId"); b.ToTable("Statuses");
        });
        modelBuilder.Entity("MarshServiceRequest.DAL.Models.User", b =>
        {
            b.Property<string>("UserName").HasMaxLength(20).HasColumnType("TEXT");
            b.Property<DateTime>("CreatedOn").HasColumnType("TEXT");
            b.Property<string>("PasswordHash").IsRequired().HasMaxLength(255).HasColumnType("TEXT");
            b.Property<int>("RoleId").HasColumnType("INTEGER");
            b.HasKey("UserName"); b.HasIndex("RoleId"); b.ToTable("Users");
        });
        modelBuilder.Entity("MarshServiceRequest.DAL.Models.ServiceRequest", b =>
        {
            b.Property<int>("RequestId").ValueGeneratedOnAdd().HasColumnType("INTEGER").HasAnnotation("Sqlite:Autoincrement", true);
            b.Property<string>("Description").IsRequired().HasMaxLength(50).HasColumnType("TEXT");
            b.Property<string>("Details").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            b.Property<string>("Justification").IsRequired().HasMaxLength(50).HasColumnType("TEXT");
            b.Property<string>("RaisedBy").IsRequired().HasMaxLength(20).HasColumnType("TEXT");
            b.Property<DateTime>("RaisedOn").HasColumnType("TEXT");
            b.Property<int>("ReqStatus").HasColumnType("INTEGER");
            b.HasKey("RequestId"); b.HasIndex("RaisedBy"); b.HasIndex("ReqStatus"); b.ToTable("ServiceRequests");
        });
        modelBuilder.Entity("MarshServiceRequest.DAL.Models.User", b =>
        {
            b.HasOne("MarshServiceRequest.DAL.Models.Role", "Role").WithMany("Users").HasForeignKey("RoleId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Role");
        });
        modelBuilder.Entity("MarshServiceRequest.DAL.Models.ServiceRequest", b =>
        {
            b.HasOne("MarshServiceRequest.DAL.Models.User", "RaisedByUser").WithMany("ServiceRequests").HasForeignKey("RaisedBy").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.HasOne("MarshServiceRequest.DAL.Models.Status", "Status").WithMany("ServiceRequests").HasForeignKey("ReqStatus").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("RaisedByUser"); b.Navigation("Status");
        });
        modelBuilder.Entity("MarshServiceRequest.DAL.Models.Role", b => b.Navigation("Users"));
        modelBuilder.Entity("MarshServiceRequest.DAL.Models.User", b => b.Navigation("ServiceRequests"));
        modelBuilder.Entity("MarshServiceRequest.DAL.Models.Status", b => b.Navigation("ServiceRequests"));
    }
}

