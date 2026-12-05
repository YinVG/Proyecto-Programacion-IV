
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

        // CREATE - Crear fotografía
        public async Task<Resultado> CrearAsync(
            FotografiaCreateViewModel modelo)
        {
            // Validar archivo vacío
            if (modelo.Archivo == null || modelo.Archivo.Length == 0)
            {
                return Resultado.Fallido(
                    "Debe seleccionar una fotografía.");
            }

            // Validar extensión
            var extension = Path.GetExtension(
                modelo.Archivo.FileName).ToLowerInvariant();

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

            if (modelo.Archivo.Length > tamanoMaximo)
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
                using (var flujo = modelo.Archivo.OpenReadStream())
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

                // Crear la entidad Fotografia
                var fotografia = new Fotografia
                {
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
    }
}
