using VentaVehiculos.Models;

namespace VentaVehiculos.Services.Interfaces;

// idActual identifica al administrador que realiza la petición.
// Evita que se quite permisos, se bloquee o se elimine a sí mismo.
public interface IUsuarioService
{
    Task<List<UsuarioListaVM>> ListarAsync();
    Task<UsuarioFormVM?> ObtenerFormularioAsync(string id);
    Task<Resultado> CrearAsync(UsuarioFormVM vm);
    Task<Resultado> ActualizarAsync(string id, UsuarioFormVM vm, string idActual);
    Task<Resultado> CambiarBloqueoAsync(string id, string idActual);
    Task<Resultado> EliminarAsync(string id, string idActual);
}
