using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Entities;
using VentaVehiculos.Models;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Services;

/**
* SERVICIO DE ROLES
* Usan roles desde AspNetRoles. 
*/
public class RolService(RoleManager<IdentityRole> roles,UserManager<Usuario> usuarios)
{
    /** 
     * Listar Roles(AspNetRoles)
     */ 
    public async Task<List<RolIndexViewModel>> ListarAsync()
    {
        // Inicializar Lista de Roles
        var lista = new List<RolIndexViewModel>();
        var rolesIdentity = await roles.Roles
            .OrderBy(rol => rol.Name)
            .ToListAsync();

        // 
        foreach (var rol in rolesIdentity)
        {
            var cantidadUsuarios = rol.Name is null ? 0 : (await usuarios.GetUsersInRoleAsync(rol.Name)).Count;
            // Definar los atributos derivados en Memoria por rol
            lista.Add(new RolIndexViewModel
            {
                Id = rol.Id,
                Nombre = rol.Name ?? "",
                CantidadUsuarios = cantidadUsuarios,
                EsProtegido = EsRolProtegido(rol.Name)
            });
        }

        return lista;
    }

    /** 
     * Lista de Nombres de Roles, Util para selects.
    */
    public async Task<List<string>> ListarNombresAsync()
    {
        return await roles.Roles
            .Where(rol => rol.Name != null)
            .OrderBy(rol => rol.Name)
            .Select(rol => rol.Name!)
            .ToListAsync();
    }

    /** 
     *Obtener un Formulario especifico Util para creacion y edicion de un Rol.
    */
    public async Task<RolFormularioViewModel?> ObtenerFormularioAsync(string id)
    {
        //Buscar por ID especifico, viene en el param
        var rol = await roles.FindByIdAsync(id);
        //Validar existe
        if (rol is null || EsRolProtegido(rol.Name))
        {
            return null;
        }

        // Retornamos el viewmodel formateado
        return new RolFormularioViewModel
        {
            Id = rol.Id,
            Nombre = rol.Name ?? ""
        };
    }

    /** 
     *Crear un Rol nuevo en la base de datos.
    */
    public async Task<Resultado> CrearAsync(RolFormularioViewModel modelo)
    {
        // Validamos que tenga un nombre
        if (string.IsNullOrWhiteSpace(modelo.Nombre))
        {
            return Resultado.Fallido("El nombre del rol es obligatorio.");
        }

        // Ejecutar Creacion con el metodo propio del Framework RoleManager<IdentityRole>
        var creado = await roles.CreateAsync(new IdentityRole(modelo.Nombre.Trim()));
        return creado.Succeeded
            ? Resultado.Correcto("El rol se creó correctamente.")
            : Errores(creado);
    }


    /** 
     *Eiditar un Rol por Id en la BD.
    */
    public async Task<Resultado> ActualizarAsync(string id, RolFormularioViewModel modelo)
    {
        var rol = await roles.FindByIdAsync(id);
        if (rol is null)
        {
            return Resultado.Fallido("No se encontró el rol.");
        }

        if (EsRolProtegido(rol.Name))
        {
            return Resultado.Fallido("Los roles básicos del sistema no se pueden renombrar.");
        }

        if (string.IsNullOrWhiteSpace(modelo.Nombre))
        {
            return Resultado.Fallido("El nombre del rol es obligatorio.");
        }

        if (rol.Name is not null && (await usuarios.GetUsersInRoleAsync(rol.Name)).Count > 0)
        {
            return Resultado.Fallido("Reasigna los usuarios antes de renombrar este rol.");
        }

        rol.Name = modelo.Nombre.Trim();
        var actualizado = await roles.UpdateAsync(rol);
        return actualizado.Succeeded
            ? Resultado.Correcto("El rol se actualizó correctamente.")
            : Errores(actualizado);
    }


    /** 
     *Eliminar un rol por ID en la base de datos.
    */
    public async Task<Resultado> EliminarAsync(string id)
    {
        var rol = await roles.FindByIdAsync(id);
        if (rol is null)
        {
            return Resultado.Fallido("No se encontró el rol.");
        }

        if (EsRolProtegido(rol.Name))
        {
            return Resultado.Fallido("Los roles básicos del sistema no se pueden eliminar.");
        }

        if (rol.Name is not null && (await usuarios.GetUsersInRoleAsync(rol.Name)).Count > 0)
        {
            return Resultado.Fallido("Reasigna los usuarios antes de eliminar este rol.");
        }

        var eliminado = await roles.DeleteAsync(rol);
        return eliminado.Succeeded
            ? Resultado.Correcto("El rol se eliminó correctamente.")
            : Errores(eliminado);
    }

    //== Utilidades ==// 
    /** Se  */
    private static bool EsRolProtegido(string? nombre) =>
        string.Equals(nombre, RolesSeguridad.Administrador, StringComparison.OrdinalIgnoreCase);

    /** Devolver Errores */ 
    private static Resultado Errores(IdentityResult resultado) =>
        Resultado.Fallido(string.Join(" ", resultado.Errors.Select(error => error.Description)));
}
