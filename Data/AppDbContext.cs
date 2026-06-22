using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API.Models.Entities;
using TechAir_Backend_API.Models.JoinTables;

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

        public DbSet<WorkOrderTechnician> WorkOrderTechnicians { get; set; }
        public DbSet<ChecklistRecord> ChecklistRecords { get; set; }
        public DbSet<WorkOrderSparePart> WorkOrderSpareParts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Siempre debes llamar a la base primero
            base.OnModelCreating(modelBuilder);

            // REGLA DE SEGURIDAD 1: Proteger el Historial (Restrict)
            // Si alguien intenta borrar un Activo (Aire Acondicionado), la base de datos
            // lo impedirá si ese equipo ya tiene Órdenes de Trabajo registradas.
            modelBuilder.Entity<WorkOrder>()
                .HasOne(o => o.Asset)
                .WithMany(a => a.WorkOrders)
                .HasForeignKey(o => o.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // REGLA DE SEGURIDAD 2: Proteger los Activos (Restrict)
            // No puedes borrar a un Cliente si aún tiene equipos físicos registrados en el sistema.
            modelBuilder.Entity<Asset>()
                .HasOne(a => a.Client)
                .WithMany(c => c.Assets)
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // REGLA DE LIMPIEZA: Borrado en Cascada (Cascade)
            // Si el administrador borra una plantilla de Checklist, queremos que todas 
            // las tareas (Items) que estaban adentro se borren automáticamente para no dejar basura.
            modelBuilder.Entity<ChecklistItem>()
                .HasOne(i => i.Checklist)
                .WithMany()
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
        }
    }
}