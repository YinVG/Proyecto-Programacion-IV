using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentaVehiculos.Entities;

namespace VentaVehiculos.Data.Configuraciones

{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.Property(u => u.NombreCompleto).IsRequired().HasMaxLength(100);
        }
    }
}
