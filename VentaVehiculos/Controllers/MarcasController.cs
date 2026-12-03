
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Models;

namespace VentaVehiculos.Controllers
{
    public class MarcasController : Controller
    {
        // Contexto que permite consultar y modificar la base de datos.
        private readonly VentaVehiculosDbContext _context;

        // Recibe el contexto mediante inyección de dependencias.
        public MarcasController(VentaVehiculosDbContext context)
        {
            _context = context;
        }

        // GET: Muestra todas las marcas registradas.
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var marcas = await _context.Marcas.ToListAsync();

            return View(marcas);
        }

        // GET: Muestra el formulario para crear una marca.
        [HttpGet]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public IActionResult Crear()
        {
            return View();
        }

        // POST: Recibe los datos del formulario y registra una marca.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public async Task<IActionResult> Crear(Marca marca)
        {
            // Comprueba que los datos recibidos sean válidos.
            if (!ModelState.IsValid)
            {
                return View(marca);
            }

            // Agrega la marca y guarda los cambios en la base de datos.
            _context.Marcas.Add(marca);
            await _context.SaveChangesAsync();

            TempData["Ok"] = "La marca se creó correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Busca una marca y muestra sus datos para editarlos.
        [HttpGet]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var marca = await _context.Marcas.FindAsync(id);

            if (marca == null)
            {
                return NotFound();
            }

            return View(marca);
        }

        // POST: Recibe los cambios y actualiza la marca.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public async Task<IActionResult> Editar(int id, Marca marca)
        {
            // Comprueba que el ID de la ruta coincida con el del modelo.
            if (id != marca.MarcaId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(marca);
            }

            // Actualiza la marca en la base de datos.
            _context.Marcas.Update(marca);
            await _context.SaveChangesAsync();

            TempData["Ok"] = "La marca se actualizó correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Muestra los datos de una marca sin modificarlos.
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Detalles(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var marca = await _context.Marcas
                .FirstOrDefaultAsync(m => m.MarcaId == id);

            if (marca == null)
            {
                return NotFound();
            }

            return View(marca);
        }

        // GET: Muestra la confirmación antes de eliminar una marca.
        [HttpGet]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var marca = await _context.Marcas.FindAsync(id);

            if (marca == null)
            {
                return NotFound();
            }

            return View(marca);
        }

        // POST: Confirma y ejecuta la eliminación de la marca.
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            var marca = await _context.Marcas.FindAsync(id);

            if (marca == null)
            {
                return NotFound();
            }

            // Elimina la marca y guarda los cambios.
            _context.Marcas.Remove(marca);
            await _context.SaveChangesAsync();

            TempData["Ok"] = "La marca se eliminó correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}
