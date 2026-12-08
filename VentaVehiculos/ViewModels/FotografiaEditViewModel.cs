using System.ComponentModel.DataAnnotations;

namespace VentaVehiculos.ViewModels
{
    public class FotografiaEditViewModel
    {
        public int FotografiaId { get; set; }

        public string? RutaFotografia { get; set; } 
        public int PublicacionId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una fotografía.")]
        public IFormFile Archivo { get; set; } = null!;
       
    }
}