using Best_Practices.Infraestructure.Factories;
using Best_Practices.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Best_Practices.Infraestructure.DependencyInjection
{
    /// <summary>
    /// Composition Root: único lugar donde se decide qué implementación concreta
    /// se usa para cada abstracción (Inversión de Dependencias / DIP).
    /// </summary>
    public class ServicesConfiguration
    {
        private readonly IConfiguration _configuration;

        public ServicesConfiguration(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            ConfigureRepositories(services);
            ConfigureVehicleFactories(services);
        }

        /// <summary>
        /// Elige el repositorio según "Persistence:Provider" en appsettings.json:
        ///   - "InMemory" (por defecto): funciona sin base de datos.
        ///   - "Database": usará DBVehicleRepository cuando el esquema esté listo.
        /// Así el cambio a BD es un cambio de configuración, no de código.
        /// </summary>
        private void ConfigureRepositories(IServiceCollection services)
        {
            var provider = _configuration?["Persistence:Provider"] ?? "InMemory";

            if (provider.Equals("Database", StringComparison.OrdinalIgnoreCase))
            {
                services.AddScoped<IVehicleRepository, DBVehicleRepository>();
            }
            else
            {
                services.AddScoped<IVehicleRepository, InMemoryVehicleRepository>();
            }
        }

        /// <summary>
        /// Registro de las fábricas (Factory Method). Para agregar un modelo nuevo
        /// basta con crear su Creator y agregar UNA línea aquí: el controlador recibe
        /// todas las fábricas como IEnumerable&lt;Creator&gt; y la vista genera los botones.
        /// </summary>
        private static void ConfigureVehicleFactories(IServiceCollection services)
        {
            services.AddSingleton<Creator, FordMustangCreator>();
            services.AddSingleton<Creator, FordExplorerCreator>();
            services.AddSingleton<Creator, FordEscapeCreator>();
        }
    }
}
