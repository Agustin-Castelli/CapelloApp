using CapelloApp.Data.Interfaces;
using CapelloApp.Data.Repositories;
using CapelloApp.Services;
using CapelloApp.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace CapelloApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            // Configuración de appsettings.json
            using var stream = FileSystem.OpenAppPackageFileAsync("appsettings.json").Result;
            using var reader = new StreamReader(stream);

            var config = new ConfigurationBuilder()
                .AddJsonStream(stream)
                .Build();

            builder.Configuration.AddConfiguration(config);

            // Registrar la cadena de conexión como Singleton
            var connectionString = config.GetConnectionString("DefaultConnection");
            builder.Services.AddSingleton(connectionString);


            // Registrar repositorios
            builder.Services.AddScoped<IOrdenServicioRepository, OrdenServicioRepository>();
            builder.Services.AddScoped<IMasDatosRepository, MasDatosRepository>();
            builder.Services.AddScoped<IMaterialesUtilizadosRepository, MaterialesUtilizadosRepository>();
            builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            builder.Services.AddScoped<IServicioRealizadoRepository, ServicioRealizadoRepository>();
            builder.Services.AddScoped<IHorasTecnicoRepository, HorasTecnicoRepository>();
            builder.Services.AddScoped<ITiposDeServicioRepository, TiposDeServicioRepository>();


            // Registrar servicios
            builder.Services.AddScoped<IOrdenServicioService, OrdenServicioService>();
            builder.Services.AddScoped<IMasDatosService, MasDatosService>();
            builder.Services.AddScoped<IMaterialesUtilizadosService, MaterialesUtilizadosService>();
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddScoped<IServicioRealizadoService, ServicioRealizadoService>();
            builder.Services.AddScoped<IHorasTecnicoService, HorasTecnicoService>();
#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
