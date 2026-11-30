namespace VentaVehiculos.Models;

/// <summary>
/// Resultado general de una operación de la aplicación.
/// </summary>
public sealed record Resultado(bool Exitoso, string Mensaje)
{
    public static Resultado Correcto(string mensaje = "La operación se realizó correctamente.") => new(true, mensaje);
    public static Resultado Fallido(string mensaje) => new(false, mensaje);
}
