using System.ComponentModel.DataAnnotations;

namespace VentaVehiculos.ViewModels;


// Declaracion de Clase ViewModel para listas e indices De ROles
public class RolIndexViewModel
{
    public string Id { get; set; } = "";
    public string Nombre { get; set; } = "";
    public int CantidadUsuarios { get; set; }
    public bool EsProtegido { get; set; }
}

// Declaracion de Clase de ViewModel para Creaciones y ediciones 
public class RolFormularioViewModel
{
    public string? Id { get; set; }

    [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
    [StringLength(256, ErrorMessage = "El nombre no puede superar los 256 caracteres.")]
    [Display(Name = "Nombre del rol")]
    public string Nombre { get; set; } = "";
}
