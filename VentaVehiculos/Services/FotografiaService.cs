using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Models;
using VentaVehiculos.ViewModels;

namespace VentaVehiculos.Services
{
    public class FotografiaService (VentaVehiculosDbContext context, IWebHostEnvironment env)
    {

        public async Task<List<Fotografia>> ListarAsync()
        {
            return await context.Fotografias.ToListAsync();



        }

        public async Task<bool> ExistePublicacionAsync(int publicacionId)
        {
            return await context.Publicaciones.AnyAsync(
                p => p.PublicacionId == publicacionId);
        }

        public async Task<Resultado> CrearAsync(FotografiaCreateViewModel modelo)
        {
            if (modelo.Archivo == null || modelo.Archivo.Length == 0)
            {
                return Resultado.Fallido("Debe seleccionar una fotografía.");
            }

            var extension = Path.GetExtension(modelo.Archivo.FileName)
            .ToLowerInvariant();

            string[] extensionesPermitidas = { ".jpg", ".jpeg", ".png" };

            if (!extensionesPermitidas.Contains(extension))
            {
                return Resultado.Fallido("La extensión no está permitida.");
            }

            const long tamanoMaximo = 5 * 1024 * 1024;
            if (modelo.Archivo.Length > tamanoMaximo)
            {
                return Resultado.Fallido("La fotografía supera los 5 MB permitidos.");
            }

            byte[] firmaJpeg = { 0xFF, 0xD8, 0xFF };
            byte[] firmaPng =
                        {
                            0x89, 0x50, 0x4E, 0x47,
                            0x0D, 0x0A, 0x1A, 0x0A
                        };

            byte[] firmaEsperada = extension == ".png"
                ? firmaPng : firmaJpeg;

            byte[] cabecera = new byte[firmaEsperada.Length];


            var carpetaImagenes = Path.Combine(env.WebRootPath, "imagenes");
            var nombreArchivo = Guid.NewGuid().ToString("N") + extension;
            var rutaCompleta = Path.Combine(carpetaImagenes, nombreArchivo);
            var rutaPublica = $"/imagenes/{nombreArchivo}";

            bool archivoCreado = false;

            try
            {
                return Resultado.Correcto("La fotografía se guardó correctamente.");


                Directory.CreateDirectory(carpetaImagenes);

                using (var archivo = new FileStream(rutaCompleta, FileMode.CreateNew))
                {
                    archivoCreado = true;
                    await modelo.Archivo.CopyToAsync(archivo);
                }

                var fotografia = new Fotografia
                {
                    PublicacionId = modelo.PublicacionId,
                    RutaFotografia = rutaPublica
                };
                context.Fotografias.Add(fotografia);
                await context.SaveChangesAsync();
                return Resultado.Correcto("La fotografía se guardó correctamente.");

            }
            catch (Exception ex)
            {
                System.IO.File.Exists(rutaCompleta);
                System.IO.File.Delete(rutaCompleta);
            }
            return Resultado.Fallido("No se pudo guardar la fotografía.");
        }



    }
}
