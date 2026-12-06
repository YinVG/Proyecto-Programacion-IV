
<<<<<<< HEAD
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
=======
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
>>>>>>> solucion-publicaciones
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Entities;
using VentaVehiculos.Models;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Controllers;

<<<<<<< HEAD
[Authorize(Roles = RolesSeguridad.Administrador + "," + RolesSeguridad.Cliente)]
public class VehiculosController(
    VentaVehiculosDbContext context,
    UserManager<Usuario> userManager) : Controller
=======
[Authorize]
public class VehiculosController(VentaVehiculosDbContext context) : Controller
>>>>>>> solucion-publicaciones
{

    [HttpGet]
    public IActionResult Index()
    {
        return RedirectToAction(nameof(Crear));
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
<<<<<<< HEAD
=======
    [Authorize(Roles = RolesSeguridad.Administrador + "," + RolesSeguridad.Cliente)]
>>>>>>> solucion-publicaciones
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
<<<<<<< HEAD
        var vehiculo = await ConsultarVehiculos()
            .FirstOrDefaultAsync(v => v.VehiculoId == id);
=======
        var vehiculo = await context.Vehiculos.FindAsync(id);
>>>>>>> solucion-publicaciones

        if (vehiculo is null)
        {
            return NotFound();
        }

        if (!await PuedeModificarAsync(id))
        {
            return Forbid();
        }

        ViewData["VehiculoId"] = id;

        return View(new VehiculoViewModel
        {
<<<<<<< HEAD
            MarcaNombre = vehiculo.Marca.Nombre,
            TipoVehiculoNombre = vehiculo.TipoVehiculo.Nombre,
=======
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

>>>>>>> solucion-publicaciones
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
<<<<<<< HEAD
        [FromRoute] int id, VehiculoViewModel formulario)
=======
        [FromRoute] int id,
        VehiculoViewModel formulario)
>>>>>>> solucion-publicaciones
    {
        var vehiculo = await context.Vehiculos.FindAsync(id);

        if (vehiculo is null)
        {
            return NotFound();
        }

        if (!await PuedeModificarAsync(id))
        {
            return Forbid();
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

        if (!await PuedeModificarAsync(id))
        {
            return Forbid();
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

        if (!await PuedeModificarAsync(id))
        {
<<<<<<< HEAD
            return Forbid();
=======
            TempData["Error"] =
                "El vehículo tiene publicaciones asociadas y no se puede eliminar.";

            return RedirectToAction(nameof(Eliminar), new { id });
>>>>>>> solucion-publicaciones
        }

        var publicaciones = await context.Publicaciones
            .Where(p => p.VehiculoId == id)
            .ToListAsync();

        var clienteId = await ObtenerClienteIdAsync();

        if (!User.IsInRole(RolesSeguridad.Administrador) &&
            (clienteId is null || publicaciones.Any(p => p.ClienteId != clienteId.Value)))
        {
            TempData["Error"] = "El vehículo tiene otras publicaciones asociadas y no se puede eliminar.";
            return RedirectToAction("Index", "Publicacion");
        }

        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            context.Publicaciones.RemoveRange(publicaciones);
            context.Vehiculos.Remove(vehiculo);

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Ok"] = "El vehículo y su publicación se eliminaron correctamente.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            return NotFound();
        }
<<<<<<< HEAD
        catch (DbUpdateException ex) when (
            ex.InnerException is SqlException { Number: 547 })
        {
            await transaction.RollbackAsync();

            TempData["Error"] = "El vehículo tiene registros asociados y no se puede eliminar.";

            return RedirectToAction(nameof(Eliminar), new { id });
        }
=======
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 547 })
        {
            TempData["Error"] =
                "El vehículo tiene registros asociados y no se puede eliminar.";

            return RedirectToAction(nameof(Eliminar), new { id });
        }

        TempData["Ok"] = "El vehículo se eliminó correctamente.";

        return RedirectToAction(nameof(Index));
>>>>>>> solucion-publicaciones
    }

    // CONSULTAS
    private IQueryable<Vehiculo> ConsultarVehiculos() =>
        context.Vehiculos.AsNoTracking()
            .Include(v => v.Marca)
            .Include(v => v.TipoVehiculo);

    private Task<bool> TienePublicacionesAsync(int id) =>
        context.Publicaciones.AnyAsync(p => p.VehiculoId == id);

<<<<<<< HEAD
    private async Task<int?> ObtenerClienteIdAsync()
    {
        var usuario = await userManager.GetUserAsync(User);

        if (usuario is null)
        {
            return null;
        }

        return await context.Clientes
            .Where(c => c.UsuarioId == usuario.Id)
            .Select(c => (int?)c.ClienteId)
            .FirstOrDefaultAsync();
    }

    private async Task<bool> PuedeModificarAsync(int vehiculoId)
    {
        if (User.IsInRole(RolesSeguridad.Administrador))
        {
            return true;
        }

        var clienteId = await ObtenerClienteIdAsync();

        if (clienteId is null)
        {
            return false;
        }

        return await context.Publicaciones.AnyAsync(p =>
            p.VehiculoId == vehiculoId &&
            p.ClienteId == clienteId.Value);
    }

    private async Task<Marca> BuscarOCrearMarcaAsync(string nombre)
    {
        nombre = nombre.Trim();

        var marca = await context.Marcas
            .FirstOrDefaultAsync(m => m.Nombre.ToLower() == nombre.ToLower());

        if (marca is not null)
        {
            return marca;
        }

        marca = new Marca
        {
            Nombre = nombre
        };

        context.Marcas.Add(marca);

        return marca;
    }

    private async Task<TipoVehiculo> BuscarOCrearTipoAsync(string nombre)
    {
        nombre = nombre.Trim();

        var tipo = await context.TipoVehiculos
            .FirstOrDefaultAsync(t => t.Nombre.ToLower() == nombre.ToLower());

        if (tipo is not null)
        {
            return tipo;
        }

        tipo = new TipoVehiculo
        {
            Nombre = nombre
        };

        context.TipoVehiculos.Add(tipo);

        return tipo;
=======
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
>>>>>>> solucion-publicaciones
    }

    // BUSCAR O CREAR TIPO DE VEHÍCULO
    private async Task<TipoVehiculo> ObtenerOCrearTipoAsync(string nombre)
    {
<<<<<<< HEAD
        if (!ModelState.IsValid)
        {
            return View(formulario);
        }

        var clienteId = await ObtenerClienteIdAsync();

        if (clienteId is null)
        {
            ModelState.AddModelError(string.Empty,
                "El usuario no tiene un registro asociado en la tabla Cliente.");

            return View(formulario);
        }

        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var marca = await BuscarOCrearMarcaAsync(formulario.MarcaNombre);
            var tipo = await BuscarOCrearTipoAsync(formulario.TipoVehiculoNombre);

            await context.SaveChangesAsync();

            vehiculo.MarcaId = marca.MarcaId;
            vehiculo.TipoVehiculoId = tipo.TipoVehiculoId;
            vehiculo.Modelo = formulario.Modelo.Trim();
            vehiculo.Anio = formulario.Anio!.Value;
            vehiculo.Kilometraje = formulario.Kilometraje!.Value;
            vehiculo.Precio = formulario.Precio!.Value;
            vehiculo.Descripcion = formulario.Descripcion.Trim();
=======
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
>>>>>>> solucion-publicaciones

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

<<<<<<< HEAD
            await context.SaveChangesAsync();

            if (esNuevo)
            {
                var publicacion = new Publicacion
                {
                    ClienteId = clienteId.Value,
                    VehiculoId = vehiculo.VehiculoId,
                    FechaPublicacion = DateTime.Now,
                    EstadoPublicacion = true,
                    Titulo = $"{marca.Nombre} {vehiculo.Modelo} {vehiculo.Anio}"
                };

                if (publicacion.Titulo.Length > 50)
                {
                    publicacion.Titulo = publicacion.Titulo[..50];
                }

                context.Publicaciones.Add(publicacion);
                await context.SaveChangesAsync();
            }

            await transaction.CommitAsync();

            TempData["Ok"] = esNuevo
                ? "El vehículo y su publicación se registraron correctamente."
                : "El vehículo se actualizó correctamente.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            return NotFound();
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is SqlException { Number: 547 })
        {
            await transaction.RollbackAsync();

            ModelState.AddModelError(string.Empty,
                "No se pudo guardar el vehículo. Revise los datos y las relaciones de la base de datos.");
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();

            ModelState.AddModelError(string.Empty,
                "No se pudo guardar el vehículo. Es posible que la marca o el tipo ya existan.");
=======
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
>>>>>>> solucion-publicaciones
        }

        return View(formulario);
    }
}
