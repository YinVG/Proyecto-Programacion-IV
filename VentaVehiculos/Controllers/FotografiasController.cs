using Microsoft.AspNetCore.Mvc;
using VentaVehiculos.Services;

namespace VentaVehiculos.Controllers
{
    public class FotografiasController (FotografiaService servicio) : Controller
    {


        public async Task<IActionResult> Index()
        {
            var fotografias = await servicio.ListarAsync();
            return View(fotografias);
        }

        
    }
}
