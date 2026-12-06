
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Models;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Controllers;

[Authorize]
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

    // CLIENTE Y ADMINISTRADOR PUEDEN PUBLICAR
    [HttpGet]
    [Authorize(Roles = RolesSeguridad.Administrador + "," + RolesSeguridad.Cliente)]
    public IActionResult Crear()
    {
        return View(new VehiculoViewModel());
    }

    [HttpPost]
    [Authorize(Roles = RolesSeguridad.Administrador + "," + RolesSeguridad.Cliente)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(VehiculoViewModel formulario)
    {
        return await GuardarAsync(new Vehiculo(), formulario);
    }

    // EDICIÓN EXCLUSIVA DEL ADMINISTRADOR
    [HttpGet]
    [Authorize(Roles = RolesSeguridad.Administrador)]
    public async Task<IActionResult> Editar(int id)
    {
        var vehiculo = await context.Vehiculos.FindAsync(id);

        if (vehiculo is null)
        {
            return NotFound();
        }

        ViewData["VehiculoId"] = id;

        return View(new VehiculoViewModel
        {
            MarcaNombre = vehiculo.MarcaId > 0
                ? await context.Marcas
                    .Where(m => m.MarcaId == vehiculo.MarcaId)
                    .Select(m => m.Nombre)
                    .FirstAsync()
                : string.Empty,

            TipoVehiculoNombre = await context.TipoVehiculos
                .Where(t => t.TipoVehiculoId == vehiculo.TipoVehiculoId)
                .Select(t => t.Nombre)
                .FirstAsync(),

            Modelo = vehiculo.Modelo,
            Anio = vehiculo.Anio,
            Kilometraje = vehiculo.Kilometraje,
            Precio = vehiculo.Precio,
            Descripcion = vehiculo.Descripcion
        });
    }

    [HttpPost]
    [Authorize(Roles = RolesSeguridad.Administrador)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        [FromRoute] int id,
        VehiculoViewModel formulario)
    {
        var vehiculo = await context.Vehiculos.FindAsync(id);

        if (vehiculo is null)
        {
            return NotFound();
        }

        ViewData["VehiculoId"] = id;

        return await GuardarAsync(vehiculo, formulario);
    }

    // ELIMINACIÓN EXCLUSIVA DEL ADMINISTRADOR
    [HttpGet]
    [Authorize(Roles = RolesSeguridad.Administrador)]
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
    [Authorize(Roles = RolesSeguridad.Administrador)]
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
            TempData["Error"] =
                "El vehículo tiene publicaciones asociadas y no se puede eliminar.";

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
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 547 })
        {
            TempData["Error"] =
                "El vehículo tiene registros asociados y no se puede eliminar.";

            return RedirectToAction(nameof(Eliminar), new { id });
        }

        TempData["Ok"] = "El vehículo se eliminó correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // CONSULTAS
    private IQueryable<Vehiculo> ConsultarVehiculos() =>
        context.Vehiculos.AsNoTracking()
            .Include(v => v.Marca)
            .Include(v => v.TipoVehiculo);

    private Task<bool> TienePublicacionesAsync(int id) =>
        context.Publicaciones.AnyAsync(p => p.VehiculoId == id);

    // BUSCAR O CREAR MARCA
    private async Task<Marca> ObtenerOCrearMarcaAsync(string nombre)
    {
        nombre = nombre.Trim();

        var marca = await context.Marcas
            .FirstOrDefaultAsync(m => m.Nombre == nombre);

        if (marca is null)
        {
            marca = new Marca
            {
                Nombre = nombre
            };

            context.Marcas.Add(marca);
        }

        return marca;
    }

    // BUSCAR O CREAR TIPO DE VEHÍCULO
    private async Task<TipoVehiculo> ObtenerOCrearTipoAsync(string nombre)
    {
        nombre = nombre.Trim();

        var tipo = await context.TipoVehiculos
            .FirstOrDefaultAsync(t => t.Nombre == nombre);

        if (tipo is null)
        {
            tipo = new TipoVehiculo
            {
                Nombre = nombre
            };

            context.TipoVehiculos.Add(tipo);
        }

        return tipo;
    }

    // GUARDAR VEHÍCULO Y CREAR PUBLICACIÓN
    private async Task<IActionResult> GuardarAsync(
        Vehiculo vehiculo,
        VehiculoViewModel formulario)
    {
        if (ModelState.IsValid)
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            Cliente? cliente = null;

            bool esNuevo = vehiculo.VehiculoId == 0;

            if (esNuevo)
            {
                cliente = await context.Clientes
                    .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

                if (cliente is null)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "El usuario no tiene un registro asociado en la tabla Cliente.");
                }
            }

            if (ModelState.IsValid)
            {
                var marca = await ObtenerOCrearMarcaAsync(
                    formulario.MarcaNombre);

                var tipo = await ObtenerOCrearTipoAsync(
                    formulario.TipoVehiculoNombre);

                vehiculo.Marca = marca;
                vehiculo.TipoVehiculo = tipo;

                vehiculo.Modelo = formulario.Modelo.Trim();
                vehiculo.Anio = formulario.Anio!.Value;
                vehiculo.Kilometraje = formulario.Kilometraje!.Value;
                vehiculo.Precio = formulario.Precio!.Value;
                vehiculo.Descripcion = formulario.Descripcion.Trim();

                if (esNuevo)
                {
                    context.Vehiculos.Add(vehiculo);

                    var titulo = $"{marca.Nombre} {vehiculo.Modelo}";

                    var publicacion = new Publicacion
                    {
                        Cliente = cliente!,
                        Vehiculo = vehiculo,
                        FechaPublicacion = DateTime.Now,
                        EstadoPublicacion = true,
                        Titulo = titulo.Length > 50
                            ? titulo[..50]
                            : titulo
                    };

                    context.Publicaciones.Add(publicacion);
                }

                try
                {
                    await context.SaveChangesAsync();

                    TempData["Ok"] = esNuevo
                        ? "El vehículo y su publicación se registraron correctamente."
                        : "El vehículo se actualizó correctamente.";

                    return RedirectToAction("Index", "Publicacion");
                }
                catch (DbUpdateConcurrencyException)
                {
                    return NotFound();
                }
                catch (DbUpdateException ex)
                    when (ex.InnerException is SqlException { Number: 547 })
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "No fue posible guardar el vehículo. Revise los datos y sus relaciones.");
                }
            }
        }

        return View(formulario);
    }
}
