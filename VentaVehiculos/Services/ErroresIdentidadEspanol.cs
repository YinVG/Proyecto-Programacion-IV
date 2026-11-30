using Microsoft.AspNetCore.Identity;

namespace VentaVehiculos.Services;

// REESCRITURA DE LOS ERRORES DE LA LIBRERIA AspNetCore.Identity a mensajes personalizados.
// Cada metodo es propio de la libreria y son consultables en: 
// Metodos: https://learn.microsoft.com/es-es/dotnet/api/microsoft.aspnetcore.identity.identityerrordescriber?view=aspnetcore-10.0

public class ErroresIdentidadEspanol : IdentityErrorDescriber
{
    // Email Duplicado
    public override IdentityError DuplicateEmail(string email)
    {
        IdentityError error = new IdentityError();
        error.Code = "DuplicateEmail";
        error.Description = "El correo '" + email + "' ya está registrado.";

        return error;
    }
    // Usuario duplicado
    public override IdentityError DuplicateUserName(string userName)
    {
        IdentityError error = new IdentityError();
        error.Code = "DuplicateUserName";
        error.Description = "El nombre de usuario '" + userName +"' ya está en uso.";

        return error;
    }
    // Correo inválido
    public override IdentityError InvalidEmail(string? email)
    {
        IdentityError error = new IdentityError();
        error.Code = "InvalidEmail";
        error.Description = "El correo '" + email + "' no es válido.";

        return error;
    }

    // Contraseña requiere un número
    public override IdentityError PasswordRequiresDigit()
    {
        IdentityError error = new IdentityError();
        error.Code = "PasswordRequiresDigit";
        error.Description = "La contraseña debe incluir al menos un número.";

        return error;
    }

    // Contraseña requiere una letra minúscula
    public override IdentityError PasswordRequiresLower()
    {
        IdentityError error = new IdentityError();
        error.Code = "PasswordRequiresLower";
        error.Description = "La contraseña debe incluir al menos una letra minúscula.";

        return error;
    }

    // Contraseña requiere un carácter especial
    public override IdentityError PasswordRequiresNonAlphanumeric()
    {
        IdentityError error = new IdentityError();
        error.Code = "PasswordRequiresNonAlphanumeric";
        error.Description = "La contraseña debe incluir al menos un carácter especial.";

        return error;
    }

    // Contraseña requiere una letra mayúscula
    public override IdentityError PasswordRequiresUpper()
    {
        IdentityError error = new IdentityError();
        error.Code = "PasswordRequiresUpper";
        error.Description = "La contraseña debe incluir al menos una letra mayúscula.";

        return error;
    }

    // Longitud mínima de la contraseña
    public override IdentityError PasswordTooShort(int length)
    {
        IdentityError error = new IdentityError();
        error.Code = "PasswordTooShort";
        error.Description = "La contraseña debe tener al menos " + length + " caracteres.";

        return error;
    }

}
