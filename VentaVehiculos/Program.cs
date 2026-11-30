using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VentaVehiculos.Data;
using VentaVehiculos.Entities;
using VentaVehiculos.Services; // Para Normalizar Errores a español
using VentaVehiculos.Services.Interfaces;

namespace VentaVehiculos
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IUsuarioService, UsuarioService>();

            // Registro del DBContext

            builder.Services.AddDbContext<VentaVehiculosDbContext>(options =>options.UseSqlServer(builder.Configuration.GetConnectionString("VentaVehiculos")));

            builder.Services.AddIdentity<Usuario, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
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
