
using System.ComponentModel.DataAnnotations;

namespace VentaVehiculos.ViewModels;

public class VehiculoViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Ingrese la marca.")]
    [StringLength(50, ErrorMessage = "La marca admite hasta 50 caracteres.")]
    [Display(Name = "Marca")]
<<<<<<< HEAD
    [Required(ErrorMessage = "Ingrese la marca.")]
    [StringLength(50, ErrorMessage = "La marca admite hasta 50 caracteres.")]
=======
>>>>>>> solucion-publicaciones
    public string MarcaNombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el tipo de vehículo.")]
    [StringLength(50, ErrorMessage = "El tipo admite hasta 50 caracteres.")]
    [Display(Name = "Tipo de vehículo")]
<<<<<<< HEAD
    [Required(ErrorMessage = "Ingrese el tipo de vehículo.")]
    [StringLength(50, ErrorMessage = "El tipo de vehículo admite hasta 50 caracteres.")]
=======
>>>>>>> solucion-publicaciones
    public string TipoVehiculoNombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el modelo.")]
    [StringLength(20, ErrorMessage = "El modelo admite hasta 20 caracteres.")]
    public string Modelo { get; set; } = string.Empty;

    [Display(Name = "Año")]
    [Required(ErrorMessage = "Ingrese el año.")]
    public short? Anio { get; set; }

    [Required(ErrorMessage = "Ingrese el kilometraje.")]
    [Range(0, int.MaxValue, ErrorMessage = "El kilometraje debe ser mayor o igual a cero.")]
    public int? Kilometraje { get; set; }

    [Required(ErrorMessage = "Ingrese el precio.")]
    public decimal? Precio { get; set; }

    [Display(Name = "Descripción")]
    [Required(ErrorMessage = "Ingrese la descripción.")]
    [StringLength(300, ErrorMessage = "La descripción admite hasta 300 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        int anioMaximo = DateTime.Today.Year + 1;

        if (Anio is short anio && (anio < 1886 || anio > anioMaximo))
        {
            yield return new ValidationResult(
                $"Ingrese un año entre 1886 y {anioMaximo}.",
                [nameof(Anio)]);
        }

        if (Precio is decimal precio &&
            (precio < 0.01m ||
             precio > 9999999999.99m ||
             decimal.Round(precio, 2) != precio))
        {
            yield return new ValidationResult(
                "Ingrese un precio positivo de hasta 10 dígitos enteros y 2 decimales.",
                [nameof(Precio)]);
        }
    }
}
