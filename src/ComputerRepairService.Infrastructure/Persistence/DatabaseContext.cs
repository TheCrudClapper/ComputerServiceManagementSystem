using ComputerRepairService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ComputerRepairService.Infrastructure.Persistence;

public partial class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; } = null!;
    public virtual DbSet<Customer> Customers { get; set; } = null!;
    public virtual DbSet<Employee> Employees { get; set; } = null!;
    public virtual DbSet<Feedback> Feedbacks { get; set; } = null!;
    public virtual DbSet<Invoice> Invoices { get; set; } = null!;
    public virtual DbSet<JobPart> JobParts { get; set; } = null!;
    public virtual DbSet<JobService> JobServices { get; set; } = null!;
    public virtual DbSet<JobStatus> JobStatuses { get; set; } = null!;
    public virtual DbSet<Part> Parts { get; set; } = null!;
    public virtual DbSet<PartCategory> PartCategories { get; set; } = null!;
    public virtual DbSet<PartOrder> PartOrders { get; set; } = null!;
    public virtual DbSet<Payment> Payments { get; set; } = null!;
    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; } = null!;
    public virtual DbSet<RepairJob> RepairJobs { get; set; } = null!;
    public virtual DbSet<Role> Roles { get; set; } = null!;
    public virtual DbSet<Schedule> Schedules { get; set; } = null!;
    public virtual DbSet<Service> Services { get; set; } = null!;
    public virtual DbSet<Supplier> Suppliers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // SQLite has no native decimal type; NUMERIC affinity keeps comparisons and SUM numeric.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?))
                {
                    property.SetColumnType("NUMERIC");
                }
            }
        }

        modelBuilder.Entity<Address>()
            .HasKey(e => e.Id);

        modelBuilder.Entity<Customer>()
            .HasOne(d => d.Address)
            .WithMany(p => p.Customers)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<Employee>()
            .HasOne(d => d.Role)
            .WithMany(p => p.Employees);

        modelBuilder.Entity<Feedback>()
            .HasOne(d => d.Job)
            .WithMany(p => p.Feedbacks)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<Invoice>()
            .HasOne(d => d.Job)
            .WithMany(p => p.Invoices)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<JobPart>()
            .HasOne(d => d.Job)
            .WithMany(p => p.JobParts)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<JobPart>()
            .HasOne(d => d.Part)
            .WithMany(p => p.JobParts)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<JobService>()
            .HasOne(d => d.Job)
            .WithMany(p => p.JobServices)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<JobService>()
            .HasOne(d => d.Service)
            .WithMany(p => p.JobServices)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<JobStatus>()
            .HasKey(e => e.Id);

        modelBuilder.Entity<Part>()
            .HasOne(d => d.PartCategory)
            .WithMany(p => p.Parts)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<PartCategory>()
            .HasKey(e => e.Id);

        modelBuilder.Entity<PartOrder>()
            .HasOne(d => d.Part)
            .WithMany(p => p.PartOrders)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<PartOrder>()
            .HasOne(d => d.Supplier)
            .WithMany(p => p.PartOrders)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<Payment>()
            .HasOne(d => d.Invoice)
            .WithMany(p => p.Payments)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<Payment>()
            .HasOne(d => d.PaymentMethodNavigation)
            .WithMany(p => p.Payments)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<PaymentMethod>()
            .HasKey(e => e.Id);

        modelBuilder.Entity<RepairJob>()
            .HasOne(d => d.Customer)
            .WithMany(p => p.RepairJobs)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<RepairJob>()
            .HasOne(d => d.JobStatusNavigation)
            .WithMany(p => p.RepairJobs)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<Role>()
            .HasKey(e => e.Id);

        modelBuilder.Entity<Schedule>()
            .HasOne(d => d.Employee)
            .WithMany(p => p.Schedules)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<Schedule>()
            .HasOne(d => d.Job)
            .WithMany(p => p.Schedules)
            .OnDelete(DeleteBehavior.ClientSetNull);

        modelBuilder.Entity<Service>()
            .HasKey(e => e.Id);

        modelBuilder.Entity<Supplier>()
            .HasOne(d => d.Address)
            .WithMany(p => p.Suppliers)
            .OnDelete(DeleteBehavior.ClientSetNull);

        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

        modelBuilder.Entity<JobStatus>().HasData(
            new JobStatus { Id = 1, StatusName = "Admitted", StatusDescription = "Repair has been admitted for diagnostics", IsActive = true, DateCreated = seedDate },
            new JobStatus { Id = 2, StatusName = "Part Complementation", StatusDescription = "Waiting for parts to arrive", IsActive = true, DateCreated = seedDate },
            new JobStatus { Id = 3, StatusName = "Pending", StatusDescription = "Repair is in progress", IsActive = true, DateCreated = seedDate },
            new JobStatus { Id = 4, StatusName = "Finished", StatusDescription = "Repair has been completed", IsActive = true, DateCreated = seedDate });

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, RoleName = "Technician", RoleDescription = "Performs hardware and software repairs", IsActive = true, DateCreated = seedDate },
            new Role { Id = 2, RoleName = "Service Advisor", RoleDescription = "Handles customer intake and communication", IsActive = true, DateCreated = seedDate },
            new Role { Id = 3, RoleName = "Manager", RoleDescription = "Supervises service operations", IsActive = true, DateCreated = seedDate });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
