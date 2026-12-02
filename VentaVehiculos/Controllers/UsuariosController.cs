using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using VentaVehiculos.Models;
using VentaVehiculos.Services;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Controllers;

[Authorize(Roles = RolesSeguridad.Administrador)]
public class UsuariosController( UsuarioService usuarioService, RolService rolService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await usuarioService.ListarAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        await PrepararRolesAsync();
        ViewData["Title"] = "Crear usuario";
        return View("Form", new UsuarioFormVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(UsuarioFormVM vm)
    {
        if (string.IsNullOrWhiteSpace(vm.Password))
        {
            ModelState.AddModelError(nameof(vm.Password), "La contraseña es obligatoria al crear un usuario.");
        }

        if (!ModelState.IsValid)
        {
            await PrepararRolesAsync(vm.Rol);
            ViewData["Title"] = "Crear usuario";
            return View("Form", vm);
        }

        var resultado = await usuarioService.CrearAsync(vm);
        if (!resultado.Exitoso)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await PrepararRolesAsync(vm.Rol);
            ViewData["Title"] = "Crear usuario";
            return View("Form", vm);
        }

        TempData["Mensaje"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(string id)
    {
        var vm = await usuarioService.ObtenerFormularioAsync(id);
        if (vm is null)
        {
            return NotFound();
        }

        await PrepararRolesAsync(vm.Rol);
        ViewData["Title"] = "Editar usuario";
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(string id, UsuarioFormVM vm)
    {
        vm.Id = id;
        if (!ModelState.IsValid)
        {
            await PrepararRolesAsync(vm.Rol);
            ViewData["Title"] = "Editar usuario";
            return View("Form", vm);
        }

        var idActual = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var resultado = await usuarioService.ActualizarAsync(id, vm, idActual);
        if (!resultado.Exitoso)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await PrepararRolesAsync(vm.Rol);
            ViewData["Title"] = "Editar usuario";
            return View("Form", vm);
        }

        TempData["Mensaje"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarBloqueo(string id)
    {
        var idActual = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var resultado = await usuarioService.CambiarBloqueoAsync(id, idActual);
        TempData[resultado.Exitoso ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(string id)
    {
        var idActual = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var resultado = await usuarioService.EliminarAsync(id, idActual);
        TempData[resultado.Exitoso ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    private async Task PrepararRolesAsync(string? seleccionado = null)
    {
        var nombresRoles = await rolService.ListarNombresAsync();
        ViewBag.Roles = new SelectList(nombresRoles, seleccionado);
    }
}
