using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentaVehiculos.Models;

namespace VentaVehiculos.Data.Configurations
{
    public class FotografiaConfiguration : IEntityTypeConfiguration<Fotografia>
    {
        public void Configure(EntityTypeBuilder<Fotografia> entity)
        {
            entity.ToTable("Fotografia", t => t.ExcludeFromMigrations());
            entity.HasKey(f => f.FotografiaId);

            entity.HasOne(f => f.Publicacion)
                .WithMany(p => p.Fotografias)
                .HasForeignKey(f => f.PublicacionId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.Property(f => f.RutaFotografia).HasColumnType("varchar(500)");
        }
    }
}