namespace VentaVehiculos.Models
{
    public class Roles
    {
        public int RolId { get; set; }

        public string Descripcion { get; set; } = null!;

        public List<Cliente> Clientes { get; set; } = new();
    }
}