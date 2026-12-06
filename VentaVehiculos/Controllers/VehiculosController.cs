using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Models;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Controllers;

[Authorize(Roles = RolesSeguridad.Administrador)]
public class VehiculosController(VentaVehiculosDbContext context) : Controller
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var vehiculos = await ConsultarVehiculos()
            .OrderBy(v => v.Marca.Nombre)
            .ThenBy(v => v.Modelo)
            .ThenBy(v => v.VehiculoId)
            .ToListAsync();

        return View(vehiculos);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Detalles(int id)
    {
        var vehiculo = await ConsultarVehiculos()
            .FirstOrDefaultAsync(v => v.VehiculoId == id);

        return vehiculo is null ? NotFound() : View(vehiculo);
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        await CargarCatalogosAsync();
        return View(new VehiculoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(VehiculoViewModel formulario)
    {
        return await GuardarAsync(new Vehiculo(), formulario);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var vehiculo = await context.Vehiculos.FindAsync(id);
        if (vehiculo is null)
        {
            return NotFound();
        }

        ViewData["VehiculoId"] = id;
        await CargarCatalogosAsync();

        return View(new VehiculoViewModel
        {
            MarcaId = vehiculo.MarcaId,
            TipoVehiculoId = vehiculo.TipoVehiculoId,
            Modelo = vehiculo.Modelo,
            Anio = vehiculo.Anio,
            Kilometraje = vehiculo.Kilometraje,
            Precio = vehiculo.Precio,
            Descripcion = vehiculo.Descripcion
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar([FromRoute] int id, VehiculoViewModel formulario)
    {
        var vehiculo = await context.Vehiculos.FindAsync(id);
        if (vehiculo is null)
        {
            return NotFound();
        }

        ViewData["VehiculoId"] = id;
        return await GuardarAsync(vehiculo, formulario);
    }

    [HttpGet]
    public async Task<IActionResult> Eliminar(int id)
    {
        var vehiculo = await ConsultarVehiculos()
            .FirstOrDefaultAsync(v => v.VehiculoId == id);

        if (vehiculo is null)
        {
            return NotFound();
        }

        ViewData["TienePublicaciones"] = await TienePublicacionesAsync(id);
        return View(vehiculo);
    }

    [HttpPost, ActionName(nameof(Eliminar))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarEliminar([FromRoute] int id)
    {
        var vehiculo = await context.Vehiculos.FindAsync(id);
        if (vehiculo is null)
        {
            return NotFound();
        }

        if (await TienePublicacionesAsync(id))
        {
            TempData["Error"] = "El vehículo tiene publicaciones asociadas y no se puede eliminar.";
            return RedirectToAction(nameof(Eliminar), new { id });
        }

        context.Vehiculos.Remove(vehiculo);

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            TempData["Error"] = "El vehículo tiene registros asociados y no se puede eliminar.";
            return RedirectToAction(nameof(Eliminar), new { id });
        }

        TempData["Ok"] = "El vehículo se eliminó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private IQueryable<Vehiculo> ConsultarVehiculos() =>
        context.Vehiculos.AsNoTracking()
            .Include(v => v.Marca)
            .Include(v => v.TipoVehiculo);

    private Task<bool> TienePublicacionesAsync(int id) =>
        context.Publicaciones.AnyAsync(p => p.VehiculoId == id);

    private async Task CargarCatalogosAsync()
    {
        var marcas = await context.Marcas.AsNoTracking()
            .OrderBy(m => m.Nombre)
            .ToListAsync();

        var tipos = await context.TipoVehiculos.AsNoTracking()
            .OrderBy(t => t.Nombre)
            .ToListAsync();

        ViewData["Marcas"] = new SelectList(
            marcas, nameof(Marca.MarcaId), nameof(Marca.Nombre));

        ViewData["TiposVehiculo"] = new SelectList(
            tipos, nameof(TipoVehiculo.TipoVehiculoId), nameof(TipoVehiculo.Nombre));
    }

    private async Task<IActionResult> GuardarAsync(
        Vehiculo vehiculo, VehiculoViewModel formulario)
    {
        if (formulario.MarcaId > 0 &&
            !await context.Marcas.AnyAsync(m => m.MarcaId == formulario.MarcaId))
        {
            ModelState.AddModelError(nameof(formulario.MarcaId),
                "La marca seleccionada no existe.");
        }

        if (formulario.TipoVehiculoId > 0 &&
            !await context.TipoVehiculos.AnyAsync(t => t.TipoVehiculoId == formulario.TipoVehiculoId))
        {
            ModelState.AddModelError(nameof(formulario.TipoVehiculoId),
                "El tipo de vehículo seleccionado no existe.");
        }

        if (ModelState.IsValid)
        {
            vehiculo.MarcaId = formulario.MarcaId;
            vehiculo.TipoVehiculoId = formulario.TipoVehiculoId;
            vehiculo.Modelo = formulario.Modelo.Trim();
            vehiculo.Anio = formulario.Anio!.Value;
            vehiculo.Kilometraje = formulario.Kilometraje!.Value;
            vehiculo.Precio = formulario.Precio!.Value;
            vehiculo.Descripcion = formulario.Descripcion.Trim();

            bool esNuevo = vehiculo.VehiculoId == 0;
            if (esNuevo)
            {
                context.Vehiculos.Add(vehiculo);
            }

            try
            {
                await context.SaveChangesAsync();

                TempData["Ok"] = esNuevo
                    ? "El vehículo se registró correctamente."
                    : "El vehículo se actualizó correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
            {
                ModelState.AddModelError(string.Empty,
                    "Revise la marca y el tipo de vehículo. El catálogo pudo haber cambiado.");
            }
        }

        await CargarCatalogosAsync();
        return View(formulario);
    }
}