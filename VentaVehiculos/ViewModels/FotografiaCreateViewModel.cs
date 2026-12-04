using System.ComponentModel.DataAnnotations;


namespace VentaVehiculos.ViewModels
{
    public class FotografiaCreateViewModel
    {

        public int PublicacionId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una fotografía.")]
        public IFormFile Archivo { get; set; } = null!;
    }
}
