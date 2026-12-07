
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Models;

namespace VentaVehiculos.Controllers
{
    public class TipoVehiculoController : Controller
    {
        // Contexto para acceder a la base de datos.
        private readonly VentaVehiculosDbContext _context;

        // Recibe el contexto mediante inyección de dependencias.
        public TipoVehiculoController(VentaVehiculosDbContext context)
        {
            _context = context;
        }

        // GET: Muestra todos los tipos de vehículos.
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var tipos = await _context.TipoVehiculos.ToListAsync();

            return View(tipos);
        }

        // Muestra el formulario para crear un tipo.
        [HttpGet]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public IActionResult Crear()
        {
            return View();
        }

        // Recibe los datos y registra un tipo de vehículo.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public async Task<IActionResult> Crear(TipoVehiculo tipoVehiculo)
        {
            if (!ModelState.IsValid)
            {
                return View(tipoVehiculo);
            }

            _context.TipoVehiculos.Add(tipoVehiculo);
            await _context.SaveChangesAsync();

            TempData["Ok"] = "El tipo de vehículo se creó correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // Busca un tipo de vehículo para editarlo.
        [HttpGet]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoVehiculo = await _context.TipoVehiculos.FindAsync(id);

            if (tipoVehiculo == null)
            {
                return NotFound();
            }

            return View(tipoVehiculo);
        }

        // Recibe los cambios y actualiza el tipo de vehículo.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public async Task<IActionResult> Editar(int id, TipoVehiculo tipoVehiculo)
        {
            if (id != tipoVehiculo.TipoVehiculoId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(tipoVehiculo);
            }

            _context.TipoVehiculos.Update(tipoVehiculo);
            await _context.SaveChangesAsync();

            TempData["Ok"] = "El tipo de vehículo se actualizó correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // Muestra los detalles de un tipo de vehículo.
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Detalles(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoVehiculo = await _context.TipoVehiculos
                .Include(t => t.Vehiculos)
                .FirstOrDefaultAsync(t => t.TipoVehiculoId == id);

            if (tipoVehiculo == null)
            {
                return NotFound();
            }

            return View(tipoVehiculo);
        }

        // Muestra la confirmación antes de eliminar.
        [HttpGet]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoVehiculo = await _context.TipoVehiculos.FindAsync(id);

            if (tipoVehiculo == null)
            {
                return NotFound();
            }

            return View(tipoVehiculo);
        }


        // Confirma y ejecuta la eliminación.
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesSeguridad.Administrador)]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            var tipoVehiculo = await _context.TipoVehiculos.FindAsync(id);

            if (tipoVehiculo == null)
            {
                return NotFound();
            }

            // Verifica si existen vehículos asociados al tipo.
            bool tieneVehiculos = await _context.Vehiculos
                .AnyAsync(v => v.TipoVehiculoId == id);

            if (tieneVehiculos)
            {
                TempData["Error"] = "No se puede eliminar este tipo de vehículo porque existen vehículos asociados.";

                return RedirectToAction(nameof(Index));
            }

            // Elimina únicamente si no existen vehículos asociados.
            _context.TipoVehiculos.Remove(tipoVehiculo);
            await _context.SaveChangesAsync();

            TempData["Ok"] = "El tipo de vehículo se eliminó correctamente.";

            return RedirectToAction(nameof(Index));
        }

    }
}
