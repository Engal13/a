using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Models.JoinTables;

using Microsoft.EntityFrameworkCore.Diagnostics;

namespace TechAir_Backend_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

        public DbSet<Asset> Assets { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<AssetType> AssetTypes { get; set; }
        public DbSet<MaintenancePlan> MaintenancePlans { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<Technician> Technicians { get; set; }
        public DbSet<SparePart> SpareParts { get; set; }
        public DbSet<Checklist> Checklists { get; set; }
        public DbSet<ChecklistItem> ChecklistItems { get; set; }
        public DbSet<PhotoRecord> PhotoRecords { get; set; }

        public DbSet<Country> Countries{get; set;}
        public DbSet<State> States{get; set;}
        public DbSet<City> Cities{get; set;}
        public DbSet<Zone> Zones{get; set;}

        public DbSet<WorkOrderTechnician> WorkOrderTechnicians { get; set; }
        public DbSet<ChecklistRecord> ChecklistRecords { get; set; }
        public DbSet<WorkOrderSparePart> WorkOrderSpareParts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>()
                .HasMany(c => c.States)
                .WithOne(s => s.Country)
                .HasForeignKey(s => s.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<State>()
                .HasMany(s => s.Cities)
                .WithOne(c => c.States)
                .HasForeignKey(c => c.StateId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<City>()
                .HasMany(s => s.Zones)
                .WithOne(z => z.City)
                .HasForeignKey(z => z.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkOrder>()
                .HasOne(o => o.Asset)
                .WithMany(a => a.WorkOrders)
                .HasForeignKey(o => o.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Asset>()
                .HasOne(a => a.Client)
                .WithMany(c => c.Assets)
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChecklistItem>()
                .HasOne(i => i.Checklist)
                .WithMany(ch => ch.ChecklistItems)
                .HasForeignKey(i => i.ChecklistId)
                .OnDelete(DeleteBehavior.Cascade);

            //Conversion de los precios

            modelBuilder.Entity<SparePart>()
                .Property(s => s.UnitCost)
                .HasColumnType("decimal(18.2)");

            modelBuilder.Entity<WorkOrderSparePart>()
                .Property(w => w.UnitCost)
                .HasColumnType("decimal(18.2)");

            //Conversion de los enums

            modelBuilder.Entity<WorkOrder>()
                .Property(w => w.Status)
                .HasConversion<string>();

            modelBuilder.Entity<WorkOrder>()
                .Property(w => w.Priority)
                .HasConversion<string>();

            modelBuilder.Entity<WorkOrder>()
                .Property(w => w.Type)
                .HasConversion<string>();

            modelBuilder.Entity<Technician>()
                .Property(t => t.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Asset>()
                .Property(a => a.CapacityUnit)
                .HasConversion<string>();

            modelBuilder.Entity<ChecklistRecord>()
                .Property(ch => ch.Status)
                .HasConversion<string>();
            modelBuilder.Entity<PhotoRecord>()
                .Property(ph => ph.Type)
                .HasConversion<string>();

            modelBuilder.Entity<Checklist>()
                .HasQueryFilter(ch => !ch.IsDeleted);
            modelBuilder.Entity<ChecklistItem>()
                .HasQueryFilter(chi => !chi.Checklist!.IsDeleted);

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning));

            base.OnConfiguring(optionsBuilder);
        }
    }
}