using Entitys.Modelos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Tienda> Tiendas { get; set; }
        public DbSet<Articulo> Articulos { get; set; }
        public DbSet<ArticuloTienda> ArticuloTiendas { get; set; }
        public DbSet<ClienteArticulo> ClienteArticulos { get; set; }

        public DbSet<StockTienda> Stock_Tienda { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<VentaDetalle> VentaDetalles { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // StockTienda Configuración
            modelBuilder.Entity<StockTienda>(entity =>
            {
                entity.ToTable("Stock_Tienda");
                entity.HasKey(e => e.IdStock);

                entity.HasOne(e => e.Articulo)
                      .WithMany()
                      .HasForeignKey(e => e.IdArticulo);

                entity.HasOne(e => e.Tienda)
                      .WithMany()
                      .HasForeignKey(e => e.IdTienda);
            });

            // Cliente Configuración
            modelBuilder.Entity<Cliente>()
                .HasKey(c => c.IdCliente);

            // ArticuloTienda Configuración (Simple si no tiene navegación inversa)
            modelBuilder.Entity<ArticuloTienda>()
                .HasKey(at => at.TiendaId); // Asegúrate de que exista esta PK

            modelBuilder.Entity<ArticuloTienda>()
                .HasOne(at => at.Tienda)
                .WithMany()
                .HasForeignKey(at => at.TiendaId);

            modelBuilder.Entity<ArticuloTienda>()
                .HasOne(at => at.Articulo)
                .WithMany()
                .HasForeignKey(at => at.ArticuloId);

            // ClienteArticulo Configuración
            modelBuilder.Entity<ClienteArticulo>()
                .HasKey(ca => ca.ClienteArticuloId); // Asegúrate de que exista esta PK

            modelBuilder.Entity<ClienteArticulo>()
                .HasOne(ca => ca.Cliente)
                .WithMany(c => c.ClienteArticulos)
                .HasForeignKey(ca => ca.ClienteId);

            modelBuilder.Entity<ClienteArticulo>()
                .HasOne(ca => ca.Articulo)
                .WithMany()
                .HasForeignKey(ca => ca.ArticuloId);

            modelBuilder.Entity<Venta>()
               .HasOne(v => v.Cliente)
               .WithMany()
               .HasForeignKey(v => v.IdCliente);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Tienda)
                .WithMany()
                .HasForeignKey(v => v.IdTienda);

            modelBuilder.Entity<VentaDetalle>()
                .HasOne(d => d.Articulo)
                .WithMany()
                .HasForeignKey(d => d.IdArticulo);
        }
    }

}
