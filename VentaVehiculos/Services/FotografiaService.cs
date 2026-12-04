using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Models;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Services
{
    public class FotografiaService (VentaVehiculosDbContext context, IWebHostEnvironment env)
    {

        public async Task<List<Fotografia>> ListarAsync()
        {
            return await context.Fotografias.ToListAsync();



        }

        public async Task<bool> ExistePublicacionAsync(int publicacionId)
        {
            return await context.Publicaciones.AnyAsync(
                p => p.PublicacionId == publicacionId);
        }


    }
}
