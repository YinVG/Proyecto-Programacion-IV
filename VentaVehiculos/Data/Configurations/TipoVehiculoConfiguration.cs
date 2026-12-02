using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentaVehiculos.Models;

namespace VentaVehiculos.Data.Configurations
{
    public class TipoVehiculoConfiguration : IEntityTypeConfiguration<TipoVehiculo>
    {
        public void Configure(EntityTypeBuilder<TipoVehiculo> entity)
        {
            entity.ToTable("TipoVehiculo", t => t.ExcludeFromMigrations());
            entity.HasKey(t => t.TipoVehiculoId);
            entity.Property(t => t.Nombre).HasColumnType("varchar(50)");
            entity.HasIndex(t => t.Nombre).IsUnique();
        }
    }
}