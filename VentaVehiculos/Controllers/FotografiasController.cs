
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using VentaVehiculos.Services;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Controllers
{
    public class FotografiasController(
        FotografiaService servicio) : Controller
    {
        // READ - Listar fotografías
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index(int? publicacionId)
        {
            if (!publicacionId.HasValue)
            {
                return RedirectToAction("Index", "Publicacion");
            }

            if (!await servicio.ExistePublicacionAsync(
                publicacionId.Value))
            {
                return NotFound();
            }
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId) ||
                !await servicio.EsPropietarioAsync(
                    publicacionId.Value, usuarioId))
            {
                return Forbid();
            }

            ViewBag.PublicacionId = publicacionId.Value;
            var fotografias = await servicio.ListarAsync(
                publicacionId.Value);

            return View(fotografias);
        }

        // GET CREATE - Mostrar formulario
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Create(int publicacionId)
        {
            var existe = await servicio.ExistePublicacionAsync(
                publicacionId);

            if (!existe)
            {
                return NotFound();
            }

            // Verificar propietario
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId) ||
                !await servicio.EsPropietarioAsync(
                    publicacionId, usuarioId))
            {
                return Forbid();
            }

            var modelo = new FotografiaCreateViewModel
            {
                PublicacionId = publicacionId
            };

            return View(modelo);
        }

        // POST CREATE - Guardar fotografía
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            FotografiaCreateViewModel modelo)
        {
            // Validar formulario
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            // Verificar publicación
            var existe = await servicio.ExistePublicacionAsync(
                modelo.PublicacionId);

            if (!existe)
            {
                return NotFound();
            }

            // Verificar propietario
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId) ||
                !await servicio.EsPropietarioAsync(
                    modelo.PublicacionId, usuarioId))
            {
                return Forbid();
            }

            // Guardar fotografía mediante el servicio
            var resultado = await servicio.CrearAsync(modelo);

            if (!resultado.Exitoso)
            {
                ModelState.AddModelError(
                    "Archivo", resultado.Mensaje);

                return View(modelo);
            }

            return RedirectToAction("Index", new { publicacionId = modelo.PublicacionId });
        }

        // GET DELETE - Mostrar confirmación
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            // Buscar fotografía
            var fotografia = await servicio.ObtenerAsync(id);

            if (fotografia == null)
            {
                return NotFound();
            }

            // Verificar propietario
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId) ||
                !await servicio.EsPropietarioAsync(
                    fotografia.PublicacionId, usuarioId))
            {
                return Forbid();
            }

            return View(fotografia);
        }

        // POST DELETE - Confirmar eliminación
        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int FotografiaId)
        {
            // Buscar fotografía
            var fotografia = await servicio.ObtenerAsync(
                FotografiaId);

            if (fotografia == null)
            {
                return NotFound();
            }

            // Verificar propietario
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId) ||
                !await servicio.EsPropietarioAsync(
                    fotografia.PublicacionId, usuarioId))
            {
                return Forbid();
            }

            // Eliminar mediante el servicio
            var resultado = await servicio.EliminarAsync(
                FotografiaId, usuarioId);

            if (!resultado.Exitoso)
            {
                ModelState.AddModelError(
                    string.Empty, resultado.Mensaje);

                return View("Delete", fotografia);
            }
            TempData["Mensaje"] = resultado.Mensaje;
            return RedirectToAction("Index", new { publicacionId = fotografia.PublicacionId });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var fotografia = await servicio.ObtenerAsync(id);

            if (fotografia == null)
            {
                return NotFound();
            }

            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId) ||
                !await servicio.EsPropietarioAsync(
                    fotografia.PublicacionId, usuarioId))
            {
                return Forbid();
            }

            var modelo = new FotografiaEditViewModel
            {
                FotografiaId = fotografia.FotografiaId,             
                PublicacionId = fotografia.PublicacionId,
                RutaFotografia = fotografia.RutaFotografia
            };

            return View(modelo);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            FotografiaEditViewModel modelo)
        {
            var fotografia = await servicio.ObtenerAsync(
                modelo.FotografiaId);

            if (fotografia == null)
            {
                return NotFound();
            }

            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId) ||
                !await servicio.EsPropietarioAsync(
                    fotografia.PublicacionId, usuarioId))
            {
                return Forbid();
            }

            // Recuperar la ruta desde la base de datos
            modelo.RutaFotografia = fotografia.RutaFotografia;
            modelo.PublicacionId = fotografia.PublicacionId;

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var resultado = await servicio.ActualizarAsync(
                modelo.FotografiaId,
                modelo.Archivo,
                usuarioId);

            if (!resultado.Exitoso)
            {
                ModelState.AddModelError(
                    "Archivo", resultado.Mensaje);
                return View(modelo);
            }

            TempData["Mensaje"] = resultado.Mensaje;
            return RedirectToAction("Index", new { publicacionId = fotografia.PublicacionId });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EstablecerPrincipal(int id)
        {
            var fotografia = await servicio.ObtenerAsync(id);

            if (fotografia == null)
            {
                return NotFound();
            }

            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId) ||
                !await servicio.EsPropietarioAsync(
                    fotografia.PublicacionId, usuarioId))
            {
                return Forbid();
            }

            var resultado = await servicio.EstablecerPrincipalAsync(
                id, usuarioId);

            if (!resultado.Exitoso)
            {
                TempData["Error"] = resultado.Mensaje;
            }
            else
            {
                TempData["Mensaje"] = resultado.Mensaje;
            }

            return RedirectToAction("Index",new { publicacionId = fotografia.PublicacionId });
        }

    }
}
