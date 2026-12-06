
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        public async Task<IActionResult> Index()
        {
            var esAdministrador = User.IsInRole(RolesSeguridad.Administrador);

            var publicaciones = _context.Publicaciones
                .Include(p => p.Cliente)
                .Include(p => p.Vehiculo)
                    .ThenInclude(v => v.Marca)
                .Include(p => p.Vehiculo)
                    .ThenInclude(v => v.TipoVehiculo)
                .AsQueryable();

            if (!esAdministrador)
            {
                publicaciones = publicaciones
                    .Where(p => p.EstadoPublicacion);
            }

            return View(await publicaciones.ToListAsync());
        }

        public async Task<IActionResult> Detalles(int? id)
        {
            if (id == null)
                return NotFound();

            var publicacion = await _context.Publicaciones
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

            var publicacion = await _context.Publicaciones
                .FirstOrDefaultAsync(p => p.PublicacionId == id);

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
            int id, string titulo, bool estadoPublicacion)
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
                    "titulo",
                    "El título es obligatorio y debe tener máximo 50 caracteres.");
            }

            if (!ModelState.IsValid)
                return View(publicacion);

            publicacion.Titulo = titulo.Trim();

            if (User.IsInRole(RolesSeguridad.Administrador))
            {
                publicacion.EstadoPublicacion = estadoPublicacion;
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

            _context.Publicaciones.Remove(publicacion);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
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
