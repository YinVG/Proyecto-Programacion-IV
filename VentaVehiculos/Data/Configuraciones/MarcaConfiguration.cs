using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentaVehiculos.Models;

namespace VentaVehiculos.Data.Configurations
{
    public class MarcaConfiguration : IEntityTypeConfiguration<Marca>
    {
        public void Configure(EntityTypeBuilder<Marca> entity)
        {
            entity.ToTable("Marca", t => t.ExcludeFromMigrations());
            entity.HasKey(m => m.MarcaId);
            entity.Property(m => m.Nombre).HasColumnType("varchar(50)");
            entity.HasIndex(m => m.Nombre).IsUnique();
        }
    }
}