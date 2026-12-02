using VentaVehiculos.Entities;

namespace VentaVehiculos.Models;

public class Cliente
{
    public int ClienteId { get; set; }

    // Perfil comercial vinculado opcionalmente a una cuenta de Identity.
    public string? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public string Nombre { get; set; } = null!;
    public string Apellido1 { get; set; } = null!;
    public string Apellido2 { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public DateTime FechaRegistro { get; set; }
    public bool Estado { get; set; }
    public List<Publicacion> Publicaciones { get; set; } = new();
}
