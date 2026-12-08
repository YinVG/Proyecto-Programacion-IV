
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using VentaVehiculos.Data;
using VentaVehiculos.Entities;
using VentaVehiculos.Models;

namespace VentaVehiculos.Controllers
{
    public class PublicacionController : Controller
    {
        private readonly VentaVehiculosDbContext _context;
        private readonly UserManager<Usuario> _userManager;

        public PublicacionController(
            VentaVehiculosDbContext context,
            UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? marcaId, int? tipoVehiculoId)
        {
            var esAdministrador = User.IsInRole(RolesSeguridad.Administrador);

            var publicaciones = _context.Publicaciones
                .Include(p => p.Fotografias)
                .Include(p => p.Cliente)
                .Include(p => p.Vehiculo)
                    .ThenInclude(v => v.Marca)
                .Include(p => p.Vehiculo)
                    .ThenInclude(v => v.TipoVehiculo)
                .Include(p => p.Fotografias)
                .AsQueryable();

            if (!esAdministrador)
            {
                publicaciones = publicaciones
                    .Where(p => p.EstadoPublicacion);
            }

            if (marcaId.HasValue)
            {
                publicaciones = publicaciones
                    .Where(p => p.Vehiculo.MarcaId == marcaId.Value);
            }

            if (tipoVehiculoId.HasValue)
            {
                publicaciones = publicaciones
                    .Where(p => p.Vehiculo.TipoVehiculoId == tipoVehiculoId.Value);
            }

            ViewBag.Marcas = new SelectList(
                await _context.Marcas.OrderBy(m => m.Nombre).ToListAsync(),
                "MarcaId",
                "Nombre",
                marcaId);

            ViewBag.TiposVehiculo = new SelectList(
                await _context.TipoVehiculos.OrderBy(t => t.Nombre).ToListAsync(),
                "TipoVehiculoId",
                "Nombre",
                tipoVehiculoId);

            return View(await publicaciones.ToListAsync());
        }

        public async Task<IActionResult> Detalles(int? id)
        {
            if (id == null)
                return NotFound();

            var publicacion = await _context.Publicaciones
                .Include(p => p.Fotografias)
                .Include(p => p.Cliente)
                .Include(p => p.Vehiculo)
                    .ThenInclude(v => v.Marca)
                .Include(p => p.Vehiculo)
                    .ThenInclude(v => v.TipoVehiculo)
                .FirstOrDefaultAsync(p => p.PublicacionId == id);

            if (publicacion == null)
                return NotFound();

            if (!publicacion.EstadoPublicacion &&
                !User.IsInRole(RolesSeguridad.Administrador))
            {
                return Forbid();
            }

            return View(publicacion);
        }

        [Authorize(Roles = RolesSeguridad.Administrador + "," + RolesSeguridad.Cliente)]
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
                return NotFound();

            var publicacion = await _context.Publicaciones.Include(p => p.Cliente).FirstOrDefaultAsync(p => p.PublicacionId == id);

            if (publicacion == null)
                return NotFound();

            if (!await PuedeModificar(publicacion))
                return Forbid();

            return View(publicacion);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesSeguridad.Administrador + "," + RolesSeguridad.Cliente)]
        public async Task<IActionResult> Editar(
            int id, string titulo, bool? estadoPublicacion)
        {
            var publicacion = await _context.Publicaciones
                .FirstOrDefaultAsync(p => p.PublicacionId == id);

            if (publicacion == null)
                return NotFound();

            if (!await PuedeModificar(publicacion))
                return Forbid();

            if (string.IsNullOrWhiteSpace(titulo) || titulo.Trim().Length > 50)
            {
                ModelState.AddModelError(
                    "Titulo",
                    "El título es obligatorio y debe tener máximo 50 caracteres.");
            }

            if (User.IsInRole(RolesSeguridad.Administrador) &&
                estadoPublicacion == null)
            {
                ModelState.AddModelError(
                    "estadoPublicacion",
                    "No se recibió el estado de la publicación.");
            }

            if (!ModelState.IsValid)
            {
                publicacion.Titulo = titulo ?? publicacion.Titulo;
                return View(publicacion);
            }

            publicacion.Titulo = titulo.Trim();

            if (User.IsInRole(RolesSeguridad.Administrador))
            {
                publicacion.EstadoPublicacion = estadoPublicacion!.Value;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        [Authorize(Roles = RolesSeguridad.Administrador + "," + RolesSeguridad.Cliente)]
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
                return NotFound();

            var publicacion = await _context.Publicaciones
                .Include(p => p.Cliente)
                .Include(p => p.Vehiculo)
                    .ThenInclude(v => v.Marca)
                .FirstOrDefaultAsync(p => p.PublicacionId == id);

            if (publicacion == null)
                return NotFound();

            if (!await PuedeModificar(publicacion))
                return Forbid();

            return View(publicacion);
        }


        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RolesSeguridad.Administrador + "," + RolesSeguridad.Cliente)]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            var publicacion = await _context.Publicaciones
                .FirstOrDefaultAsync(p => p.PublicacionId == id);

            if (publicacion == null)
                return NotFound();

            if (!await PuedeModificar(publicacion))
                return Forbid();

            // Obtener el vehículo asociado a la publicación.
            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(v => v.VehiculoId == publicacion.VehiculoId);

            if (vehiculo == null)
                return NotFound();

            // Iniciar transacción.
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Obtener las fotografías asociadas a la publicación.
                var fotografias = await _context.Fotografias
                    .Where(f => f.PublicacionId == publicacion.PublicacionId)
                    .ToListAsync();

                // Eliminar primero los registros de fotografías.
                _context.Fotografias.RemoveRange(fotografias);

                // Eliminar después la publicación.
                _context.Publicaciones.Remove(publicacion);

                // Eliminar finalmente el vehículo asociado.
                _context.Vehiculos.Remove(vehiculo);

                await _context.SaveChangesAsync();

                // Confirmar las eliminaciones.
                await transaction.CommitAsync();

                TempData["Ok"] =
                    "La publicación, sus fotografías y el vehículo asociado se eliminaron correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        private async Task<bool> PuedeModificar(Publicacion publicacion)
        {
            if (User.IsInRole(RolesSeguridad.Administrador))
                return true;

            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
                return false;

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.UsuarioId == usuario.Id);

            return cliente != null && publicacion.ClienteId == cliente.ClienteId;
        }
    }
}
