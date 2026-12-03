
using Microsoft.AspNetCore.Mvc;
using VentaVehiculos.Data;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Models;

namespace VentaVehiculos.Controllers
{
    public class MarcasController : Controller
    {
        private readonly VentaVehiculosDbContext _context;

        // VentaVehiculosDbContext administra la inyeccion de depencias a la BD
        public MarcasController(VentaVehiculosDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var marcas = await _context.Marcas.ToListAsync();

            return View(marcas);
    
        }




    }
}
