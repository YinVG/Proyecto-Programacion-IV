using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Entities;
using VentaVehiculos.Models;
using VentaVehiculos.ViewModels;
using VentaVehiculos.Services;

namespace VentaVehiculos.Controllers;

[Authorize(Roles = RolesSeguridad.Administrador + "," + RolesSeguridad.Cliente)]
public class VehiculosController(
    VentaVehiculosDbContext context,
    UserManager<Usuario> userManager,
    IWebHostEnvironment environment,
    ClienteServices clienteServices) : Controller 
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
    [Authorize(Roles = RolesSeguridad.Administrador + "," + RolesSeguridad.Cliente)]
    public async Task<IActionResult> Crear()
    {
        //Lista de Clientes 
        await CargarClientesPermitidosAsync();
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

        ViewData["VehiculoId"] = id;
        await CargarClientesPermitidosAsync();

        return View(new VehiculoViewModel
        {
            MarcaNombre = vehiculo.Marca.Nombre,
            TipoVehiculoNombre = vehiculo.TipoVehiculo.Nombre,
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

        ViewData["TienePublicaciones"] =
            await TienePublicacionesAsync(id);

        return View(vehiculo);
    }

    [HttpPost, ActionName(nameof(Eliminar))]
    [Authorize(Roles = RolesSeguridad.Administrador)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarEliminar(
        [FromRoute] int id)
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

        var publicaciones = await context.Publicaciones
            .Where(p => p.VehiculoId == id)
            .ToListAsync();

        var clienteId = await ObtenerClienteIdAsync();

        if (!User.IsInRole(RolesSeguridad.Administrador) &&
            (clienteId is null ||
             publicaciones.Any(p => p.ClienteId != clienteId.Value)))
        {
            TempData["Error"] =
                "El vehículo tiene otras publicaciones asociadas y no se puede eliminar.";

            return RedirectToAction("Index", "Publicacion");
        }

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            context.Publicaciones.RemoveRange(publicaciones);
            context.Vehiculos.Remove(vehiculo);

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Ok"] =
                "El vehículo y su publicación se eliminaron correctamente.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            return NotFound();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 547 })
        {
            await transaction.RollbackAsync();

            TempData["Error"] =
                "El vehículo tiene registros asociados y no se puede eliminar.";

            return RedirectToAction(nameof(Eliminar), new { id });
        }
    }

    // CONSULTAS
    private IQueryable<Vehiculo> ConsultarVehiculos() =>
        context.Vehiculos.AsNoTracking()
            .Include(v => v.Marca)
            .Include(v => v.TipoVehiculo);

    private Task<bool> TienePublicacionesAsync(int id) =>
        context.Publicaciones.AnyAsync(p => p.VehiculoId == id);

    // OBTENER CLIENTE DEL USUARIO AUTENTICADO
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

    // VERIFICAR SI EL USUARIO PUEDE MODIFICAR EL VEHÍCULO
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

    // BUSCAR O CREAR MARCA
    private async Task<Marca> BuscarOCrearMarcaAsync(string nombre)
    {
        nombre = nombre.Trim();

        var marca = await context.Marcas
            .FirstOrDefaultAsync(m =>
                m.Nombre.ToLower() == nombre.ToLower());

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

    // BUSCAR O CREAR TIPO DE VEHÍCULO
    private async Task<TipoVehiculo> BuscarOCrearTipoAsync(
        string nombre)
    {
        nombre = nombre.Trim();

        var tipo = await context.TipoVehiculos
            .FirstOrDefaultAsync(t =>
                t.Nombre.ToLower() == nombre.ToLower());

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
    }

    // GUARDAR VEHÍCULO Y CREAR PUBLICACIÓN
    private async Task<IActionResult> GuardarAsync(
        Vehiculo vehiculo,
        VehiculoViewModel formulario)
    {
        if (!ModelState.IsValid)
        {
            await CargarClientesPermitidosAsync();
            return View(formulario);
        }

        bool esNuevo = vehiculo.VehiculoId == 0;

        int? clienteId = null;

        if (esNuevo)
        {
            if (User.IsInRole(RolesSeguridad.Administrador))
            {
                var clienteSeleccionado = formulario.ClienteId.HasValue
                    ? await clienteServices.getClienteById(formulario.ClienteId.Value)
                    : null;

                if (clienteSeleccionado is null)
                {
                    ModelState.AddModelError(nameof(formulario.ClienteId),"Seleccione un cliente activo.");
                    await CargarClientesPermitidosAsync();
                    return View(formulario);
                }

                clienteId = clienteSeleccionado.ClienteId;
            }
            else
            {
                clienteId = await ObtenerClienteIdAsync();

                if (clienteId is null)
                {
                    ModelState.AddModelError(string.Empty,"El usuario no tiene un registro asociado en la tabla Cliente.");
                    await CargarClientesPermitidosAsync();
                    return View(formulario);
                }
            }
        }

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            var marca = await BuscarOCrearMarcaAsync(
                formulario.MarcaNombre);

            var tipo = await BuscarOCrearTipoAsync(
                formulario.TipoVehiculoNombre);

            // Guardar catálogos para obtener sus identificadores.
            await context.SaveChangesAsync();

            vehiculo.MarcaId = marca.MarcaId;
            vehiculo.TipoVehiculoId = tipo.TipoVehiculoId;

            vehiculo.Modelo = formulario.Modelo.Trim();
            vehiculo.Anio = formulario.Anio!.Value;
            vehiculo.Kilometraje = formulario.Kilometraje!.Value;
            vehiculo.Precio = formulario.Precio!.Value;
            vehiculo.Descripcion = formulario.Descripcion.Trim();

            if (esNuevo)
            {
                context.Vehiculos.Add(vehiculo);
            }

            await context.SaveChangesAsync();

            // Crear publicación automáticamente al registrar.
            if (esNuevo)
            {
                var titulo =
                    $"{marca.Nombre} {vehiculo.Modelo} {vehiculo.Anio}";

                var publicacion = new Publicacion
                {
                    ClienteId = clienteId!.Value,
                    VehiculoId = vehiculo.VehiculoId,
                    FechaPublicacion = DateTime.Now,
                    EstadoPublicacion = true,
                    Titulo = titulo.Length > 50
                        ? titulo[..50]
                        : titulo
                };

                context.Publicaciones.Add(publicacion);

                await context.SaveChangesAsync();

                // Guardar fotografía si el usuario seleccionó una.
                if (formulario.Fotografia is { Length: > 0 })
                {
                    var extension = Path.GetExtension(formulario.Fotografia.FileName)
                        .ToLowerInvariant();

                    var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png" };

                    if (!extensionesPermitidas.Contains(extension) ||
                        formulario.Fotografia.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError(
                            nameof(formulario.Fotografia),
                            "Seleccione una imagen JPG o PNG de máximo 5 MB.");

                        await transaction.RollbackAsync();
                        await CargarClientesPermitidosAsync();
                        return View(formulario);
                    }

                    var carpeta = Path.Combine(
                        environment.WebRootPath,
                        "uploads",
                        "vehiculos");

                    Directory.CreateDirectory(carpeta);

                    var nombreArchivo = $"{Guid.NewGuid()}{extension}";
                    var rutaFisica = Path.Combine(carpeta, nombreArchivo);

                    await using (var stream = new FileStream(rutaFisica, FileMode.Create))
                    {
                        await formulario.Fotografia.CopyToAsync(stream);
                    }

                    var fotografia = new Fotografia
                    {
                        PublicacionId = publicacion.PublicacionId,
                        RutaFotografia = $"/uploads/vehiculos/{nombreArchivo}"
                    };

                    context.Fotografias.Add(fotografia);

                    await context.SaveChangesAsync();
                }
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
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 547 })
        {
            await transaction.RollbackAsync();

            ModelState.AddModelError(
                string.Empty,
                "No se pudo guardar el vehículo. Revise los datos y las relaciones de la base de datos.");
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();

            ModelState.AddModelError(
                string.Empty,
                "No se pudo guardar el vehículo. Es posible que la marca o el tipo ya existan.");
        }

        await CargarClientesPermitidosAsync();
        return View(formulario);
    }

    //Crear Lista de Cliente para select al admin o el cliente por defecto
    private async Task CargarClientesPermitidosAsync()
    {
        if (User.IsInRole(RolesSeguridad.Administrador))
        {
            ViewBag.Clientes = await clienteServices.getClientesActivos();
            return;
        }

        var usuario = await userManager.GetUserAsync(User);
        var cliente = usuario is null
            ? null
            : await clienteServices.GetClienteByUsuarioId(usuario.Id);

        ViewBag.Clientes = cliente is null
            ? new List<Cliente>()
            : new List<Cliente> { cliente };
    }
}
