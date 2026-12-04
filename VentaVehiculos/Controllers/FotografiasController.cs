using Microsoft.AspNetCore.Mvc;
using VentaVehiculos.Services;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Controllers
{
    public class FotografiasController (FotografiaService servicio) : Controller
    {


        public async Task<IActionResult> Index()
        {
            var fotografias = await servicio.ListarAsync();
            return View(fotografias);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int publicacionId)
        {
            var existe = await servicio.ExistePublicacionAsync(publicacionId);

            if (!existe)
            {
                return NotFound();
            }

            var modelo = new FotografiaCreateViewModel
            {
                PublicacionId = publicacionId
            };

            return View(modelo);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FotografiaCreateViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            var existe = await servicio.ExistePublicacionAsync(modelo.PublicacionId);
            if (!existe)
            {
                return NotFound();
            }
            return View(modelo);
        }

    }
}
