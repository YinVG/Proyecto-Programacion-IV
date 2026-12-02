using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentaVehiculos.Models;

namespace VentaVehiculos.Data.Configurations
{
    public class PublicacionConfiguration : IEntityTypeConfiguration<Publicacion>
    {
        public void Configure(EntityTypeBuilder<Publicacion> entity)
        {
            entity.ToTable("Publicacion", t => t.ExcludeFromMigrations());
            entity.HasKey(p => p.PublicacionId);

            entity.HasOne(p => p.Cliente)
                .WithMany(c => c.Publicaciones)
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.Vehiculo)
                .WithMany(v => v.Publicaciones)
                .HasForeignKey(p => p.VehiculoId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.Property(p => p.FechaPublicacion).HasColumnType("datetime");
            entity.Property(p => p.EstadoPublicacion).HasColumnType("bit");
            entity.Property(p => p.Titulo).HasColumnType("varchar(50)");
        }
    }
}