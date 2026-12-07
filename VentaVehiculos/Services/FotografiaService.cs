
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Models;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Services
{
    public class FotografiaService(
        VentaVehiculosDbContext context,
        IWebHostEnvironment env)
    {
        // READ - Listar fotografías
        public async Task<List<Fotografia>> ListarAsync()
        {
            return await context.Fotografias.ToListAsync();
        }

        // Verificar existencia de publicación
        public async Task<bool> ExistePublicacionAsync(int publicacionId)
        {
            return await context.Publicaciones.AnyAsync(
                p => p.PublicacionId == publicacionId);
        }

        // Verificar propietario de la publicación
        public async Task<bool> EsPropietarioAsync(
            int publicacionId, string usuarioId)
        {
            return await context.Publicaciones.AnyAsync(
                p => p.PublicacionId == publicacionId
                && p.Cliente.UsuarioId == usuarioId);
        }

        // Buscar una fotografía por ID
        public async Task<Fotografia?> ObtenerAsync(int id)
        {
            return await context.Fotografias.FindAsync(id);
        }
        private async Task<Resultado> ValidarArchivoAsync(IFormFile archivo)
        {
            // Validar archivo vacío
            if (archivo == null || archivo.Length == 0)
            {
                return Resultado.Fallido(
                    "Debe seleccionar una fotografía.");
            }

            // Validar extensión
            var extension = Path.GetExtension(
                archivo.FileName).ToLowerInvariant();

            string[] extensionesPermitidas =
            {
     ".jpg", ".jpeg", ".png"
 };

            if (!extensionesPermitidas.Contains(extension))
            {
                return Resultado.Fallido(
                    "La extensión no está permitida.");
            }

            // Validar tamaño máximo
            const long tamanoMaximo = 5 * 1024 * 1024;

            if (archivo.Length > tamanoMaximo)
            {
                return Resultado.Fallido(
                    "La fotografía supera los 5 MiB permitidos.");
            }

            // Firmas de archivos JPEG y PNG
            byte[] firmaJpeg = { 0xFF, 0xD8, 0xFF };

            byte[] firmaPng =
            {
     0x89, 0x50, 0x4E, 0x47,
     0x0D, 0x0A, 0x1A, 0x0A
 };

            byte[] firmaEsperada = extension == ".png"
                ? firmaPng : firmaJpeg;

            byte[] cabecera = new byte[firmaEsperada.Length];

            // Leer la cabecera del archivo
            try
            {
                using (var flujo = archivo.OpenReadStream())
                {
                    await flujo.ReadExactlyAsync(cabecera);
                }
            }
            catch (Exception)
            {
                return Resultado.Fallido(
                    "No se pudo leer el archivo.");
            }

            // Comparar las firmas
            if (!cabecera.SequenceEqual(firmaEsperada))
            {
                return Resultado.Fallido(
                    "El archivo no es una imagen válida.");
            }


            return Resultado.Correcto();
        }
        // CREATE - Crear fotografía
        public async Task<Resultado> CrearAsync(
            FotografiaCreateViewModel modelo)
        {
            var validacion = await ValidarArchivoAsync(modelo.Archivo);

            if (!validacion.Exitoso)
            {
                return validacion;
            }

            var extension = Path.GetExtension(
                modelo.Archivo.FileName).ToLowerInvariant();

            // Generar las rutas de almacenamiento
            var carpetaImagenes = Path.Combine(
                env.WebRootPath, "imagenes");

            var nombreArchivo =
                Guid.NewGuid().ToString("N") + extension;

            var rutaCompleta = Path.Combine(
                carpetaImagenes, nombreArchivo);

            var rutaPublica = $"/imagenes/{nombreArchivo}";

            bool archivoCreado = false;

            try
            {
                // Crear la carpeta si no existe
                Directory.CreateDirectory(carpetaImagenes);

                // Guardar físicamente la fotografía
                using (var archivo = new FileStream(
                    rutaCompleta, FileMode.CreateNew))
                {
                    archivoCreado = true;

                    await modelo.Archivo.CopyToAsync(archivo);
                }

                var tieneFotografias = await context.Fotografias.AnyAsync(
                f => f.PublicacionId == modelo.PublicacionId);

                // Crear la entidad Fotografia
                var fotografia = new Fotografia
                {

                    EsPrincipal = !tieneFotografias,
                    PublicacionId = modelo.PublicacionId,
                    RutaFotografia = rutaPublica

                };

                // Guardar el registro en SQL Server
                context.Fotografias.Add(fotografia);

                await context.SaveChangesAsync();

                return Resultado.Correcto(
                    "La fotografía se guardó correctamente.");
            }
            catch (Exception)
            {
                // Intentar eliminar el archivo si falla el guardado
                try
                {
                    if (archivoCreado &&
                        System.IO.File.Exists(rutaCompleta))
                    {
                        System.IO.File.Delete(rutaCompleta);
                    }
                }
                catch (Exception)
                {
                    return Resultado.Fallido(
                        "Ocurrió un error de almacenamiento y limpieza.");
                }

                return Resultado.Fallido(
                    "No se pudo guardar la fotografía.");
            }
        }

        // DELETE - Eliminar fotografía
        public async Task<Resultado> EliminarAsync(
            int id, string usuarioId)
        {
            // Buscar la fotografía
            var fotografia = await ObtenerAsync(id);

            if (fotografia == null)
            {
                return Resultado.Fallido(
                    "No se encontró la fotografía.");
            }

            // Verificar permisos del usuario
            if (string.IsNullOrWhiteSpace(usuarioId) ||
                !await EsPropietarioAsync(
                    fotografia.PublicacionId, usuarioId))
            {
                return Resultado.Fallido(
                    "No tiene permiso para eliminar esta fotografía.");
            }

            // Recuperar la ruta física
            var nombreArchivo = Path.GetFileName(
                fotografia.RutaFotografia);

            var rutaCompleta = Path.Combine(
                env.WebRootPath, "imagenes", nombreArchivo);

            // Eliminar el registro de SQL Server
            context.Fotografias.Remove(fotografia);

            await context.SaveChangesAsync();

            // Eliminar el archivo físico
            if (System.IO.File.Exists(rutaCompleta))
            {
                System.IO.File.Delete(rutaCompleta);
            }

            return Resultado.Correcto(
                "La fotografía se eliminó correctamente.");


        }

        public async Task<Resultado> ActualizarAsync(
            int id, IFormFile archivo, string usuarioId)
        {
            // Buscar la fotografía
            var fotografia = await ObtenerAsync(id);

            if (fotografia == null)
            {
                return Resultado.Fallido(
                    "No se encontró la fotografía.");
            }

            // Verificar permisos del propietario
            if (string.IsNullOrWhiteSpace(usuarioId) ||
                !await EsPropietarioAsync(
                    fotografia.PublicacionId, usuarioId))
            {
                return Resultado.Fallido(
                    "No tiene permiso para modificar esta fotografía.");
            }

            // Validar la nueva fotografía
            var validacion = await ValidarArchivoAsync(archivo);

            if (!validacion.Exitoso)
            {
                return validacion;
            }

            // Recuperar la ruta anterior
            var rutaAnterior = fotografia.RutaFotografia;

            var nombreAnterior = Path.GetFileName(rutaAnterior);

            var carpetaImagenes = Path.Combine(
                env.WebRootPath, "imagenes");

            // Comprobar que la imagen anterior pertenece al módulo
            if (rutaAnterior != $"/imagenes/{nombreAnterior}" ||
                !Guid.TryParseExact(
                    Path.GetFileNameWithoutExtension(nombreAnterior),
                    "N", out _))
            {
                return Resultado.Fallido(
                    "La ruta de la fotografía anterior no es válida.");
            }

            var rutaFisicaAnterior = Path.Combine(
                carpetaImagenes, nombreAnterior);

            // Generar el nombre de la nueva fotografía
            var extension = Path.GetExtension(
                archivo.FileName).ToLowerInvariant();

            var nombreArchivo =
                Guid.NewGuid().ToString("N") + extension;

            var rutaCompleta = Path.Combine(
                carpetaImagenes, nombreArchivo);

            var rutaPublica = $"/imagenes/{nombreArchivo}";

            bool archivoCreado = false;

            // Guardar la nueva fotografía
            try
            {
                Directory.CreateDirectory(carpetaImagenes);

                using (var nuevoArchivo = new FileStream(
                    rutaCompleta, FileMode.CreateNew))
                {
                    archivoCreado = true;

                    await archivo.CopyToAsync(nuevoArchivo);
                }
            }
            catch (Exception)
            {
                try
                {
                    if (archivoCreado &&
                        System.IO.File.Exists(rutaCompleta))
                    {
                        System.IO.File.Delete(rutaCompleta);
                    }
                }
                catch (Exception)
                {
                    return Resultado.Fallido(
                        "Ocurrió un error de almacenamiento y limpieza.");
                }

                return Resultado.Fallido(
                    "No se pudo guardar la nueva fotografía.");
            }

            // Actualizar el registro existente en SQL Server
            try
            {
                fotografia.RutaFotografia = rutaPublica;

                await context.SaveChangesAsync();
            }
            catch (Exception)
            {
                // Conservar ambos archivos si no podemos
                // confirmar el resultado de la actualización.
                return Resultado.Fallido(
                    "No se pudo confirmar la actualización de la fotografía.");
            }

            // Eliminar la fotografía anterior
            try
            {
                if (System.IO.File.Exists(rutaFisicaAnterior))
                {
                    System.IO.File.Delete(rutaFisicaAnterior);
                }
            }
            catch (Exception)
            {
                return Resultado.Correcto(
                    "Fotografía actualizada, pero no se pudo eliminar el archivo anterior.");
            }

            return Resultado.Correcto(
                "La fotografía se actualizó correctamente.");
        }

        public async Task<Resultado> EstablecerPrincipalAsync(
            int id, string usuarioId)
        {
            try
            {
                await using var transaccion =
                    await context.Database.BeginTransactionAsync(
                        System.Data.IsolationLevel.Serializable);

                // Buscar la fotografía seleccionada
                var fotografia = await ObtenerAsync(id);

                if (fotografia == null)
                {
                    return Resultado.Fallido(
                        "No se encontró la fotografía.");
                }

                // Verificar permisos del propietario
                if (string.IsNullOrWhiteSpace(usuarioId) ||
                    !await EsPropietarioAsync(
                        fotografia.PublicacionId, usuarioId))
                {
                    return Resultado.Fallido(
                        "No tiene permiso para modificar esta fotografía.");
                }

                // Comprobar si ya es la principal
                if (fotografia.EsPrincipal)
                {
                    await transaccion.CommitAsync();

                    return Resultado.Correcto(
                        "La fotografía ya es la principal.");
                }

                // Buscar la fotografía principal actual
                var principalActual = await context.Fotografias
                    .FirstOrDefaultAsync(f =>
                        f.PublicacionId == fotografia.PublicacionId
                        && f.EsPrincipal);

                // Desmarcar la fotografía principal anterior
                if (principalActual != null)
                {
                    principalActual.EsPrincipal = false;

                    await context.SaveChangesAsync();
                }

                // Establecer la nueva fotografía principal
                fotografia.EsPrincipal = true;

                await context.SaveChangesAsync();

                // Confirmar ambos cambios
                await transaccion.CommitAsync();

                return Resultado.Correcto(
                    "La fotografía se estableció como principal correctamente.");
            }
            catch (Exception)
            {
                return Resultado.Fallido(
                    "No se pudo cambiar la fotografía principal.");
            }
        }

    }

}

