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

            const string collation = "Latin1_General_CI_AI";

            // ── Cliente ──────────────────────────────────────────────

            modelBuilder.Entity<Client>(e =>
            {
                e.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .UseCollation(collation);

                e.Property(c => c.Email)
                    .HasMaxLength(150)
                    .UseCollation(collation);

                e.Property(c => c.Phone).HasMaxLength(30);
                e.Property(c => c.BillingAddress).HasMaxLength(200);

                e.HasIndex(c => c.Name).IsUnique();
                e.HasIndex(c => c.Email).IsUnique();
            });

            // ── Técnico ──────────────────────────────────────────────

            modelBuilder.Entity<Technician>(e =>
            {
                e.Property(t => t.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .UseCollation(collation);

                e.Property(t => t.Email).HasMaxLength(150);
                e.Property(t => t.Phone).HasMaxLength(30);

                e.Property(t => t.Level).IsRequired();
                e.Property(t => t.ZoneId).IsRequired();

                e.Property(t => t.Status).HasConversion<string>();

                e.Property(t => t.HourlyRate).HasColumnType("decimal(18,2)");
            });

            // ── Equipo (Asset) ───────────────────────────────────────

            modelBuilder.Entity<Asset>(e =>
            {
                e.Property(a => a.Serial)
                    .IsRequired()
                    .HasMaxLength(100)
                    .UseCollation(collation);

                e.Property(a => a.Brand)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation(collation);

                e.Property(a => a.Model)
                    .IsRequired()
                    .HasMaxLength(100)
                    .UseCollation(collation);

                e.Property(a => a.ExactAddress).HasMaxLength(255);
                e.Property(a => a.ReferencePoint).HasMaxLength(255);

                e.Property(a => a.CapacityUnit).HasConversion<string>();
                e.Property(a => a.ZoneId).IsRequired();
                e.Property(a => a.ClientId).IsRequired();
                e.Property(a => a.AssetTypeId).IsRequired();

                e.HasIndex(a => a.Serial).IsUnique();

                e.HasOne(a => a.Client)
                    .WithMany(c => c.Assets)
                    .HasForeignKey(a => a.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Tipo de Equipo ───────────────────────────────────────

            modelBuilder.Entity<AssetType>(e =>
            {
                e.Property(at => at.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation(collation);

                e.HasIndex(at => at.Name).IsUnique();
            });

            // ── Repuesto ─────────────────────────────────────────────

            modelBuilder.Entity<SparePart>(e =>
            {
                e.Property(s => s.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .UseCollation(collation);

                e.Property(s => s.UnitCost).HasColumnType("decimal(18,2)");

                e.HasIndex(s => s.Name).IsUnique();
            });

            // ── Checklist ────────────────────────────────────────────

            modelBuilder.Entity<Checklist>(e =>
            {
                e.Property(ch => ch.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .UseCollation(collation);

                e.Property(ch => ch.AssetTypeId).IsRequired();

                e.HasIndex(ch => ch.Name).IsUnique();
                e.HasQueryFilter(ch => !ch.IsDeleted);
            });

            modelBuilder.Entity<ChecklistItem>(e =>
            {
                e.Property(ci => ci.TaskDescription)
                    .IsRequired()
                    .HasMaxLength(255)
                    .UseCollation(collation);

                e.HasOne(i => i.Checklist)
                    .WithMany(ch => ch.ChecklistItems)
                    .HasForeignKey(i => i.ChecklistId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasQueryFilter(chi => !chi.Checklist!.IsDeleted);
            });

            // ── Plan de Mantenimiento ────────────────────────────────

            modelBuilder.Entity<MaintenancePlan>(e =>
            {
                e.Property(mp => mp.MaintenancePlanName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .UseCollation(collation);

                e.Property(mp => mp.FrequencyInDays).IsRequired();
                e.Property(mp => mp.AssetId).IsRequired();
                e.Property(mp => mp.ComplexityLevel).IsRequired();

                e.HasIndex(mp => mp.MaintenancePlanName).IsUnique();
            });

            // ── Orden de Trabajo ─────────────────────────────────────

            modelBuilder.Entity<WorkOrder>(e =>
            {
                e.Property(w => w.Description)
                    .IsRequired()
                    .HasMaxLength(200);

                e.Property(w => w.ComplexityLevel).IsRequired();
                e.Property(w => w.ClientId).IsRequired();
                e.Property(w => w.AssetId).IsRequired();

                e.Property(w => w.Status).HasConversion<string>();
                e.Property(w => w.Priority).HasConversion<string>();
                e.Property(w => w.Type).HasConversion<string>();

                e.HasOne(o => o.Asset)
                    .WithMany(a => a.WorkOrders)
                    .HasForeignKey(o => o.AssetId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Foto ─────────────────────────────────────────────────

            modelBuilder.Entity<PhotoRecord>(e =>
            {
                e.Property(ph => ph.Description)
                    .IsRequired()
                    .HasMaxLength(255);

                e.Property(ph => ph.UploadDate).IsRequired();
                e.Property(ph => ph.Type).HasConversion<string>();
            });

            // ── Zonas Geográficas ────────────────────────────────────

            modelBuilder.Entity<Country>(e =>
            {
                e.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation(collation);

                e.HasIndex(c => c.Name).IsUnique();

                e.HasMany(c => c.States)
                    .WithOne(s => s.Country)
                    .HasForeignKey(s => s.CountryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<State>(e =>
            {
                e.Property(s => s.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation(collation);

                e.Property(s => s.CountryId).IsRequired();

                e.HasMany(s => s.Cities)
                    .WithOne(c => c.States)
                    .HasForeignKey(c => c.StateId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<City>(e =>
            {
                e.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation(collation);

                e.Property(c => c.StateId).IsRequired();

                e.HasMany(c => c.Zones)
                    .WithOne(z => z.City)
                    .HasForeignKey(z => z.CityId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Zone>(e =>
            {
                e.Property(z => z.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .UseCollation(collation);

                e.Property(z => z.CityId).IsRequired();
            });

            // ── Tablas de Unión ──────────────────────────────────────

            modelBuilder.Entity<ChecklistRecord>(e =>
            {
                e.Property(ch => ch.Status)
                    .IsRequired()
                    .HasConversion<string>();

                e.Property(ch => ch.Notes).HasMaxLength(255);
            });

            modelBuilder.Entity<WorkOrderSparePart>(e =>
            {
                e.Property(w => w.QuantityUsed).IsRequired();
                e.Property(w => w.UnitCost).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<WorkOrderTechnician>(e =>
            {
                e.Property(w => w.HoursWorked).IsRequired();
            });
        }

        // ── Trim y Auditoría automáticos al guardar ──

        public override int SaveChanges()
        {
            TrimStrings();
            SetAuditFields();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            TrimStrings();
            SetAuditFields();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void SetAuditFields()
        {
            var entries = ChangeTracker.Entries<AuditableEntity>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
                
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }
        }

        private void TrimStrings()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                foreach (var property in entry.Properties)
                {
                    if (property.CurrentValue is string texto)
                    {
                        property.CurrentValue = texto.Trim();
                    }
                }
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning));

            base.OnConfiguring(optionsBuilder);
        }
    }
}