using System;
using System.Data.Entity;
using SEMANA8EVALUACIONP1.Models;

namespace SEMANA8EVALUACIONP1.Data
{
    public class FacturacionContext : DbContext
    {
        public FacturacionContext() : base("DefaultConnection")
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetallesFactura { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>()
                .HasMany(c => c.Facturas)
                .WithRequired(f => f.Cliente)
                .HasForeignKey(f => f.ClienteId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Factura>()
                .HasMany(f => f.DetallesFactura)
                .WithRequired(df => df.Factura)
                .HasForeignKey(df => df.FacturaId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Producto>()
                .HasMany(p => p.DetallesFactura)
                .WithRequired(df => df.Producto)
                .HasForeignKey(df => df.ProductoId)
                .WillCascadeOnDelete(false);
        }
    }
}
