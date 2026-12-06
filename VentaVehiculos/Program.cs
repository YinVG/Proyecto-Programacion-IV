using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Entities;
using VentaVehiculos.Services; // Para Normalizar Errores a español

namespace VentaVehiculos
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //== SERVICIOS ==//

            //USUARIOS
            builder.Services.AddScoped<UsuarioService>();
            //ROLES
            builder.Services.AddScoped<RolService>();

            //FOTOGRAFIAS
            builder.Services.AddScoped<FotografiaService>();

            // Registro del DBContext

            builder.Services.AddDbContext<VentaVehiculosDbContext>(options =>options.UseSqlServer(builder.Configuration.GetConnectionString("VentaVehiculos")));

            // REGLAS PARA CREDENCIALES(CONTRASENAS, USUARIOS, EMAILS)
            builder.Services.AddIdentity<Usuario, IdentityRole>(options =>
            {
                // CANTIDAD DE CARACTERES
                options.Password.RequiredLength = 6;
                //REQUIERE Mayusc, minusc, no alfanumericos
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                // EMAILL UNICO
                options.User.RequireUniqueEmail = true;
                //INTENTOS DE INGRESO
                options.Lockout.MaxFailedAccessAttempts = 99;
                //TIEMPO DE BLOQUEO
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddEntityFrameworkStores<VentaVehiculosDbContext>()
            .AddErrorDescriber<ErroresIdentidadEspanol>()
            .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Cuenta/Login";
                options.LogoutPath = "/Cuenta/Logout";
                options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
            });
            builder.Services.Configure<SecurityStampValidatorOptions>(o=> o.ValidationInterval = TimeSpan.FromMinutes(5));

            
            var app = builder.Build();
            //Seeder
            await DatosIdentidadSeed.SembrarAsync(app.Services);

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            // El orden importa: primero se identifica al usuario (cookie) y luego se revisan sus permisos app.UseAuthentication(); 
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
