using Microsoft.EntityFrameworkCore;
using WMS.Models;

namespace WMS.Data
{
    public class WMSContext : DbContext
    {
        public WMSContext(DbContextOptions<WMSContext> options) : base(options)
        {
        }

        public DbSet<Resource> Resources { get; set; }
        public DbSet<UnitOfMeasure> UnitOfMeasures { get; set; }
        public DbSet<InboundDocument> InboundDocuments { get; set; }
        public DbSet<InboundResource> InboundResources { get; set; }
        public DbSet<Balance> Balances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Уникальные индексы для предотвращения дубликатов
            modelBuilder.Entity<Resource>()
                .HasIndex(r => r.Name)
                .IsUnique();

            modelBuilder.Entity<UnitOfMeasure>()
                .HasIndex(u => u.Name)
                .IsUnique();

            modelBuilder.Entity<InboundDocument>()
                .HasIndex(d => d.DocumentNumber)
                .IsUnique();

            // Сделать связь между InboundDocument и InboundResource обязательной
            modelBuilder.Entity<InboundDocument>()
                .HasMany(id => id.InboundResources)
                .WithOne(ir => ir.InboundDocument)
                .HasForeignKey(ir => ir.InboundDocumentId)
                .IsRequired();

            // Настройка связей для InboundResource с Resource и UnitOfMeasure (если необходимо)
            modelBuilder.Entity<InboundResource>()
                .HasOne(ir => ir.Resource)
                .WithMany() // Уберите .WithMany() если у Resource нет коллекции InboundResources
                .HasForeignKey(ir => ir.ResourceId);

            modelBuilder.Entity<InboundResource>()
                .HasOne(ir => ir.UnitOfMeasure)
                .WithMany() // Уберите .WithMany() если у UnitOfMeasure нет коллекции InboundResources
                .HasForeignKey(ir => ir.UnitOfMeasureId);

            // Настройка связей для Balance с Resource и UnitOfMeasure
            modelBuilder.Entity<Balance>()
                .HasOne(b => b.Resource)
                .WithMany() // Уберите .WithMany() если у Resource нет коллекции Balances
                .HasForeignKey(b => b.ResourceId);

            modelBuilder.Entity<Balance>()
                .HasOne(b => b.UnitOfMeasure)
                .WithMany() // Уберите .WithMany() если у UnitOfMeasure нет коллекции Balances
                .HasForeignKey(b => b.UnitOfMeasureId);

            base.OnModelCreating(modelBuilder);
        }
    }
}