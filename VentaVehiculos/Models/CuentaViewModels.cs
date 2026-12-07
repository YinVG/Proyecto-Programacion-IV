using System.ComponentModel.DataAnnotations;

namespace VentaVehiculos.Models
{
    public class CuentaViewModels
    {
    }

    public class LoginVM
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Correo no válido.")]
        [Display(Name = "Correo")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = "";

        [Display(Name = "Recordarme")]
        public bool Recordarme { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class RegistroVM
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(20)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = "";

        [Required(ErrorMessage = "El primer apellido es obligatorio.")]
        [MaxLength(20)]
        [Display(Name = "Primer apellido")]
        public string Apellido1 { get; set; } = "";

        [Required(ErrorMessage = "El segundo apellido es obligatorio.")]
        [MaxLength(20)]
        [Display(Name = "Segundo apellido")]
        public string Apellido2 { get; set; } = "";

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Correo no válido.")]
        [Display(Name = "Correo")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = "";
    }
}
