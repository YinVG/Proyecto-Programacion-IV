
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Entities;
using VentaVehiculos.Models;

namespace VentaVehiculos.Data
{
    // herencia nuestra clase hereda las funcionalidades de DbContext de net 10
    public class VentaVehiculosDbContext : IdentityDbContext<Usuario>
    {
        // constructor recibe las opciones de configuración del contexto
        public VentaVehiculosDbContext(DbContextOptions<VentaVehiculosDbContext> options) : base(options)
        {

            // propiedades futuras del constructor
        }

        // DbSet para representar las entidades que administra EF Core.

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Fotografia> Fotografias { get; set; }

        public DbSet<Marca> Marcas { get; set; }

        public DbSet<Publicacion> Publicaciones { get; set; }

        public DbSet<TipoVehiculo> TipoVehiculos { get; set; }

        public DbSet<Vehiculo> Vehiculos { get; set; }


        // metodo para aplicar fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Obligatorio: configura las tablas de Identity antes que las propias
            base.OnModelCreating(modelBuilder);

            // Secuencia para el número de pedido visible al cliente (guía 6.4)
            modelBuilder.HasSequence<int>("NumerosPedido")
                .StartsAt(1000)
                .IncrementsBy(1);

            // Aplica todas las clases IEntityTypeConfiguration<T> de Data/Configurations
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(VentaVehiculosDbContext).Assembly);
        }
    }
}
