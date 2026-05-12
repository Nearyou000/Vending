using Microsoft.EntityFrameworkCore;
using Vending.Core.Entities;

namespace Vending.Data.Context;

public class VendingDbContext : DbContext
{
    public VendingDbContext(DbContextOptions<VendingDbContext> options) : base(options) { }

    public DbSet<VendingMachine> VendingMachines { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<News> News { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Modem> Modems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Уникальные индексы
        modelBuilder.Entity<VendingMachine>()
            .HasIndex(vm => vm.SerialNumber)
            .IsUnique();

        modelBuilder.Entity<VendingMachine>()
            .HasIndex(vm => vm.InventoryNumber)
            .IsUnique();

        // Связи
        modelBuilder.Entity<VendingMachine>()
            .HasOne(vm => vm.Company)
            .WithMany(c => c.VendingMachines)
            .HasForeignKey(vm => vm.CompanyId);

        modelBuilder.Entity<VendingMachine>()
            .HasOne(vm => vm.LastVerifier)
            .WithMany()
            .HasForeignKey(vm => vm.LastVerifierUserId);

        modelBuilder.Entity<VendingMachine>()
            .HasOne(vm => vm.Modem)
            .WithMany(m => m.VendingMachines)
            .HasForeignKey(vm => vm.ModemId);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.VendingMachine)
            .WithMany(vm => vm.Sales)
            .HasForeignKey(s => s.VendingMachineId);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Product)
            .WithMany(p => p.Sales)
            .HasForeignKey(s => s.ProductId);

        modelBuilder.Entity<MaintenanceRecord>()
            .HasOne(mr => mr.VendingMachine)
            .WithMany(vm => vm.MaintenanceRecords)
            .HasForeignKey(mr => mr.VendingMachineId);

        modelBuilder.Entity<MaintenanceRecord>()
            .HasOne(mr => mr.Performer)
            .WithMany(u => u.MaintenanceRecords)
            .HasForeignKey(mr => mr.PerformerUserId);

        modelBuilder.Entity<Notification>()
            .HasOne(n => n.VendingMachine)
            .WithMany()
            .HasForeignKey(n => n.VendingMachineId);
    }
}