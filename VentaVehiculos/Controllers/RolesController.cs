using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VentaVehiculos.Models;
using VentaVehiculos.Services;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Controllers;

[Authorize(Roles = RolesSeguridad.Administrador)]
public class RolesController(RolService rolService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await rolService.ListarAsync());
    }

    [HttpGet]
    public IActionResult Crear()
    {
        ViewData["Title"] = "Crear rol";
        return View("Form", new RolFormularioViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(RolFormularioViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Crear rol";
            return View("Form", modelo);
        }

        var resultado = await rolService.CrearAsync(modelo);
        if (!resultado.Exitoso)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            ViewData["Title"] = "Crear rol";
            return View("Form", modelo);
        }

        TempData["Mensaje"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(string id)
    {
        var modelo = await rolService.ObtenerFormularioAsync(id);
        if (modelo is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Editar rol";
        return View("Form", modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(string id, RolFormularioViewModel modelo)
    {
        modelo.Id = id;
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Editar rol";
            return View("Form", modelo);
        }

        var resultado = await rolService.ActualizarAsync(id, modelo);
        if (!resultado.Exitoso)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            ViewData["Title"] = "Editar rol";
            return View("Form", modelo);
        }

        TempData["Mensaje"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(string id)
    {
        var resultado = await rolService.EliminarAsync(id);
        TempData[resultado.Exitoso ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }
}
