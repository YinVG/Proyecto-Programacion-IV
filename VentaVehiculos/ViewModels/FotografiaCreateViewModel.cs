using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace VentaVehiculos.ViewModels;

public class FotografiaCreateViewModel
{
    [Required(ErrorMessage = "Seleccione una fotografía.")]
    [Display(Name = "Fotografía")]
    public IFormFile Archivo { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una publicación válida.")]
    public int PublicacionId { get; set; }
}
