using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentaVehiculos.Models;

namespace VentaVehiculos.Data.Configurations
{
    public class VehiculoConfiguration : IEntityTypeConfiguration<Vehiculo>
    {
        public void Configure(EntityTypeBuilder<Vehiculo> entity)
        {
            entity.ToTable("Vehiculo", t => t.ExcludeFromMigrations());
            entity.HasKey(v => v.VehiculoId);

            entity.HasOne(v => v.Marca)
                .WithMany(m => m.Vehiculos)
                .HasForeignKey(v => v.MarcaId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(v => v.TipoVehiculo)
                .WithMany(t => t.Vehiculos)
                .HasForeignKey(v => v.TipoVehiculoId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.Property(v => v.Modelo).HasColumnType("varchar(20)");
            entity.Property(v => v.Anio).HasColumnType("smallint");
            entity.Property(v => v.Kilometraje).HasColumnType("int");
            entity.Property(v => v.Precio).HasColumnType("decimal(12,2)");
            entity.Property(v => v.Descripcion).HasColumnType("varchar(300)");
        }
    }
}