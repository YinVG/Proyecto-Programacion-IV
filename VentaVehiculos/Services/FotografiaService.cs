using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Models;

namespace VentaVehiculos.Services
{
    public class FotografiaService (VentaVehiculosDbContext context, IWebHostEnvironment env)
    {

        public async Task<List<Fotografia>> ListarAsync()
        {
            return await context.Fotografias.ToListAsync();


        }

    }
}
