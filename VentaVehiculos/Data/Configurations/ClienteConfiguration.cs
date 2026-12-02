using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentaVehiculos.Entities;
using VentaVehiculos.Models;

namespace VentaVehiculos.Data.Configurations
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> entity)
        {
            entity.ToTable("Cliente", t => t.ExcludeFromMigrations());
            entity.HasKey(c => c.ClienteId);

            entity.HasOne(c => c.Usuario)
                .WithOne()
                .HasForeignKey<Cliente>(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(c => c.UsuarioId).IsUnique().HasFilter("[UsuarioId] IS NOT NULL");
            entity.Property(c => c.UsuarioId).HasColumnType("nvarchar(450)");
            entity.Property(c => c.Nombre).HasColumnType("varchar(20)");
            entity.Property(c => c.Apellido1).HasColumnType("varchar(20)");
            entity.Property(c => c.Apellido2).HasColumnType("varchar(20)");
            entity.Property(c => c.Correo).HasColumnType("varchar(100)");
            entity.HasIndex(c => c.Correo).IsUnique();
            entity.Property(c => c.FechaRegistro).HasColumnType("datetime");
            entity.Property(c => c.Estado).HasColumnType("bit");
        }
    }
}

