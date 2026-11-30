using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VentaVehiculos.Entities;
using VentaVehiculos.Models;

namespace VentaVehiculos.Controllers;

public class CuentaController(
    UserManager<Usuario> usuarios,
    SignInManager<Usuario> sesion) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginVM { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var resultado = await sesion.PasswordSignInAsync(
            vm.Email,
            vm.Password,
            vm.Recordarme,
            lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            {
                return LocalRedirect(vm.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(
            string.Empty,
            resultado.IsLockedOut
                ? "La cuenta está bloqueada (por intentos fallidos o por el administrador)."
                : "Correo o contraseña incorrectos.");

        return View(vm);
    }

    [HttpGet]
    public IActionResult Registro() => View(new RegistroVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registro(RegistroVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var usuario = new Usuario
        {
            UserName = vm.Email,
            Email = vm.Email,
            NombreCompleto = vm.NombreCompleto
        };

        var resultado = await usuarios.CreateAsync(usuario, vm.Password);

        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors.DistinctBy(error => error.Description))
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(vm);
        }

        var resultadoRol = await usuarios.AddToRoleAsync(usuario, RolesSeguridad.Empleado);
        if (!resultadoRol.Succeeded)
        {
            var resultadoEliminar = await usuarios.DeleteAsync(usuario);

            foreach (var error in resultadoRol.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            foreach (var error in resultadoEliminar.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    $"No se pudo revertir el registro incompleto: {error.Description}");
            }

            return View(vm);
        }

        await sesion.SignInAsync(usuario, isPersistent: false);

        TempData["Ok"] = $"Bienvenido, {usuario.NombreCompleto}.";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await sesion.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccesoDenegado() => View();
}
