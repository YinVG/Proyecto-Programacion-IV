using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Entities;
using VentaVehiculos.Models;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Services;

/**
* Servicio para gestionar Usuarios por medio de AspNetCore.Identity

La tabla de Usuarios creada por AspNetCore.Identity contiene:

Id	nvarchar(450)	Identificador único del usuario (PK).
UserName	nvarchar(256)	Nombre de usuario.
NormalizedUserName	nvarchar(256)	Nombre de usuario normalizado para búsquedas.
Email	nvarchar(256)	Correo electrónico.
NormalizedEmail	nvarchar(256)	Correo normalizado para búsquedas.
EmailConfirmed	bit	Indica si el correo fue confirmado.
PasswordHash	nvarchar(max)	Hash de la contraseña.
SecurityStamp	nvarchar(max)	Sello utilizado para la validación de sesiones.
ConcurrencyStamp	nvarchar(max)	Identificador para controlar modificaciones concurrentes.
PhoneNumber	nvarchar(max)	Número telefónico.
PhoneNumberConfirmed	bit	Indica si el teléfono fue confirmado.
TwoFactorEnabled	bit	Indica si está habilitada la autenticación de dos factores.
LockoutEnd	datetimeoffset(7)	Fecha y hora de finalización del bloqueo.
LockoutEnabled	bit	Indica si la cuenta admite bloqueos.
AccessFailedCount	int	Cantidad de intentos fallidos de autenticación
*/
public class UsuarioService( UserManager<Usuario> usuarios, RoleManager<IdentityRole> roles, VentaVehiculosDbContext db)
{
    // Listar Usuarios
    public async Task<List<UsuarioListaVM>> ListarAsync()
    {
        var lista = new List<UsuarioListaVM>();
        var usuariosDb = await usuarios.Users
            .OrderBy(usuario => usuario.NombreCompleto)
            .ToListAsync();

        foreach (var usuario in usuariosDb)
        {
            var rolesUsuario = await usuarios.GetRolesAsync(usuario);
            lista.Add(new UsuarioListaVM
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email ?? usuario.UserName ?? "",
                Rol = string.Join(", ", rolesUsuario),
                Bloqueado = usuario.LockoutEnd > DateTimeOffset.UtcNow
            });
        }

        return lista;
    }

    // Pre Rellenar el formulario con datos del usuario
    public async Task<UsuarioFormVM?> ObtenerFormularioAsync(string id)
    {
        var usuario = await usuarios.FindByIdAsync(id);
        if (usuario is null)
        {
            return null;
        }

        var rolesUsuario = await usuarios.GetRolesAsync(usuario);
        return new UsuarioFormVM
        {
            Id = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            Email = usuario.Email ?? "",
            Rol = rolesUsuario.FirstOrDefault() ?? ""
        };
    }

    // Crear Usuarios
    public async Task<Resultado> CrearAsync(UsuarioFormVM vm)
    {
        //Validar datos
        var datos = ValidarDatos(vm);
        if (datos is not null)
        {
            return datos;
        }
        // Validar el rol asociado al usuario
        var validacion = await ValidarRolAsync(vm.Rol);
        if (validacion is not null)
        {
            return validacion;
        }

        // Tiene Contraseña
        if (string.IsNullOrWhiteSpace(vm.Password))
        {
            return Resultado.Fallido("La contraseña es obligatoria al crear un usuario.");
        }
        // Iniciar Transaccion
        await using var transaccion = await db.Database.BeginTransactionAsync();
        var email = vm.Email.Trim();
        // Nuevo Usuario - NewEmptyEntity
        var usuario = new Usuario
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            NombreCompleto = vm.NombreCompleto.Trim()
        };

        var creado = await usuarios.CreateAsync(usuario, vm.Password);
        if (!creado.Succeeded)
        {
            await transaccion.RollbackAsync();
            return Errores(creado);
        }

        var agregadoAlRol = await usuarios.AddToRoleAsync(usuario, vm.Rol);
        if (!agregadoAlRol.Succeeded)
        {
            await transaccion.RollbackAsync();
            return Errores(agregadoAlRol);
        }

        await transaccion.CommitAsync();
        return Resultado.Correcto("El usuario se creó correctamente.");
    }

    // Actualizar Usuarios
    public async Task<Resultado> ActualizarAsync(string id, UsuarioFormVM vm, string idActual)
    {
        var datos = ValidarDatos(vm);
        if (datos is not null)
        {
            return datos;
        }

        var usuario = await usuarios.FindByIdAsync(id);
        if (usuario is null)
        {
            return Resultado.Fallido("No se encontró el usuario.");
        }

        var validacion = await ValidarRolAsync(vm.Rol);
        if (validacion is not null)
        {
            return validacion;
        }

        var rolesAnteriores = (await usuarios.GetRolesAsync(usuario)).ToList();
        var cambiaRol = rolesAnteriores.Count != 1
            || !rolesAnteriores.Contains(vm.Rol, StringComparer.OrdinalIgnoreCase);

        if (string.Equals(id, idActual, StringComparison.Ordinal) && cambiaRol)
        {
            return Resultado.Fallido("No puedes cambiar tu propio rol.");
        }

        await using var transaccion = await db.Database.BeginTransactionAsync();

        if (!string.IsNullOrWhiteSpace(vm.Password))
        {
            var token = await usuarios.GeneratePasswordResetTokenAsync(usuario);
            var cambio = await usuarios.ResetPasswordAsync(usuario, token, vm.Password);
            if (!cambio.Succeeded)
            {
                await transaccion.RollbackAsync();
                return Errores(cambio);
            }
        }

        usuario.NombreCompleto = vm.NombreCompleto.Trim();
        usuario.Email = vm.Email.Trim();
        usuario.UserName = usuario.Email;
        usuario.EmailConfirmed = true;

        var actualizado = await usuarios.UpdateAsync(usuario);
        if (!actualizado.Succeeded)
        {
            await transaccion.RollbackAsync();
            return Errores(actualizado);
        }

        if (cambiaRol)
        {
            if (rolesAnteriores.Count > 0)
            {
                var quitados = await usuarios.RemoveFromRolesAsync(usuario, rolesAnteriores);
                if (!quitados.Succeeded)
                {
                    await transaccion.RollbackAsync();
                    return Errores(quitados);
                }
            }

            var agregado = await usuarios.AddToRoleAsync(usuario, vm.Rol);
            if (!agregado.Succeeded)
            {
                await transaccion.RollbackAsync();
                return Errores(agregado);
            }
        }

        await transaccion.CommitAsync();
        return Resultado.Correcto("El usuario se actualizó correctamente.");
    }

    // Bloqueo de Usuarios
    public async Task<Resultado> CambiarBloqueoAsync(string id, string idActual)
    {
        // NO Bloquearte a ti mismo
        if (string.Equals(id, idActual, StringComparison.Ordinal))
        {
            return Resultado.Fallido("No puedes bloquear tu propia cuenta.");
        }
        // Obtenemos al usuario
        var usuario = await usuarios.FindByIdAsync(id);
        if (usuario is null)
        {
            return Resultado.Fallido("No se encontró el usuario.");
        }
        // ACCESO A LA BD POR MEDIO DE TRANSACCIONES - BEGIN - COMMIT
        await using var transaccion = await db.Database.BeginTransactionAsync();
        // Validar que su tiempo de bloqueo haya pasados
        var estaBloqueado = usuario.LockoutEnd > DateTimeOffset.UtcNow;
        // Metodo Integrado de UserManager
        var habilitado = await usuarios.SetLockoutEnabledAsync(usuario, true);
        if (!habilitado.Succeeded)
        {
            await transaccion.RollbackAsync();
            return Errores(habilitado);
        }
        // Asignar nueva fecha al bloqueo
        var fechaBloqueo = await usuarios.SetLockoutEndDateAsync(usuario, estaBloqueado ? null : DateTimeOffset.MaxValue);
        if (!fechaBloqueo.Succeeded)
        {
            await transaccion.RollbackAsync();
            return Errores(fechaBloqueo);
        }

        if (estaBloqueado)
        {
            var reiniciado = await usuarios.ResetAccessFailedCountAsync(usuario);
            if (!reiniciado.Succeeded)
            {
                await transaccion.RollbackAsync();
                return Errores(reiniciado);
            }
        }

        // El cambio de sello invalida las cookies activas cuando Identity vuelva a validarlas.
        var sello = await usuarios.UpdateSecurityStampAsync(usuario);
        if (!sello.Succeeded)
        {
            await transaccion.RollbackAsync();
            return Errores(sello);
        }

        await transaccion.CommitAsync();
        return Resultado.Correcto(estaBloqueado ? "La cuenta se desbloqueó correctamente." : "La cuenta se bloqueó correctamente.");
    }

    // Eliminacion de Usuarios
    public async Task<Resultado> EliminarAsync(string id, string idActual)
    {
        if (string.Equals(id, idActual, StringComparison.Ordinal))
        {
            return Resultado.Fallido("No puedes eliminar tu propia cuenta.");
        }

        var usuario = await usuarios.FindByIdAsync(id);
        if (usuario is null)
        {
            return Resultado.Fallido("No se encontró el usuario.");
        }

        var eliminado = await usuarios.DeleteAsync(usuario);
        return eliminado.Succeeded
            ? Resultado.Correcto("El usuario se eliminó correctamente.")
            : Errores(eliminado);
    }

    // Validacion de Roles
    private async Task<Resultado?> ValidarRolAsync(string rol)
    {
        // No rol vacio
        if (string.IsNullOrWhiteSpace(rol))
        {
            return Resultado.Fallido("El rol seleccionado no es válido.");
        }
        // Rol exise en BD
        if (!await roles.RoleExistsAsync(rol))
        {
            return Resultado.Fallido("El rol seleccionado no está creado en Identity.");
        }

        return null;
    }

    // Validar Datos que no pueden estar vacios.
    private static Resultado? ValidarDatos(UsuarioFormVM vm)
    {
        if (string.IsNullOrWhiteSpace(vm.NombreCompleto))
        {
            return Resultado.Fallido("El nombre completo es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(vm.Email))
        {
            return Resultado.Fallido("El correo es obligatorio.");
        }

        return null;
    }

    //Encapsulamiento de Errores
    private static Resultado Errores(IdentityResult resultado) =>
        Resultado.Fallido(string.Join(" ", resultado.Errors.Select(error => error.Description)));
}
