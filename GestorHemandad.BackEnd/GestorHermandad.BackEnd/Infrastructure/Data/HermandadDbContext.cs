using Hermandad.BackEnd.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hermandad.BackEnd.Infrastructure.Data
{
    /// <summary>
    /// Contexto de base de datos de la hermandad
    /// </summary>
    public class HermandadDbContext : DbContext
    {
        /// <summary>
        /// Constructor del contexto de base de datos
        /// </summary>
        /// <param name="options">Opciones de configuración del contexto</param>
        public HermandadDbContext(DbContextOptions<HermandadDbContext> options)
            : base(options) { }

        /// <summary>
        /// Tabla de hermanos
        /// </summary>
        public DbSet<Hermano> Hermanos { get; set; }
        /// <summary>
        /// Tabla de recibos
        /// </summary>
        public DbSet<Recibo> Recibos { get; set; }

        /// <summary>
        /// Configuración del modelo de datos
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Hermano>()
                .Property(h => h.Enabled)
                .HasDefaultValue(true);

            modelBuilder.Entity<Recibo>()
                .Property(r => r.Enabled)
                .HasDefaultValue(true);

            modelBuilder.Entity<Recibo>()
                .Property(r => r.FechaEmision)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Recibo>()
                .Property(r => r.Estado)
                .HasDefaultValue((byte)0);

            modelBuilder.Entity<Recibo>()
                .Property(r => r.Importe)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Recibo>()
                .HasOne(r => r.Hermano)
                .WithMany()
                .HasForeignKey(r => r.HermanoId);
        }
    }
}