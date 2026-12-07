using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Models;

namespace VentaVehiculos.Services
{
    public class ClienteServices(VentaVehiculosDbContext context)
    {
        public async Task<Cliente?> getClienteById(int clienteId)
        {
            return await context.Clientes
                .FirstOrDefaultAsync(cliente => cliente.ClienteId == clienteId && cliente.Estado);
        }

        public async Task<Cliente?> GetClienteByUsuarioId(string usuarioId)
        {
            return await context.Clientes
                .FirstOrDefaultAsync(cliente => cliente.UsuarioId == usuarioId && cliente.Estado);
        }

        public async Task<List<Cliente>> getClientesActivos()
        {
            return await context.Clientes
                .Where(cliente => cliente.Estado)
                .OrderBy(cliente => cliente.Nombre)
                .ThenBy(cliente => cliente.Apellido1)
                .ThenBy(cliente => cliente.Apellido2)
                .ToListAsync();
        }
        
    }
}
