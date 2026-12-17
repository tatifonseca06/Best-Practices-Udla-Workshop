using Best_Practices.Infraestructure.Factories;
using Best_Practices.Models;
using Best_Practices.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Best_Practices.Controllers
{
    /// <summary>
    /// Controlador de la página principal.
    ///
    /// Depende únicamente de abstracciones (IVehicleRepository y Creator), que el
    /// contenedor de dependencias inyecta por el constructor (DIP). No sabe si los
    /// datos están en memoria o en base de datos, ni cómo se arma cada modelo.
    /// </summary>
    public class HomeController : Controller
    {
        private const string ErrorKey = "ErrorMessage";

        private readonly ILogger<HomeController> _logger;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IEnumerable<Creator> _creators;

        public HomeController(
            IVehicleRepository vehicleRepository,
            IEnumerable<Creator> creators,
            ILogger<HomeController> logger)
        {
            _vehicleRepository = vehicleRepository;
            _creators = creators;
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Corrección principal del reporte de QA: antes se leía directamente
            // VehicleCollection.Instance, saltándose el repositorio. Ahora la vista se
            // alimenta SOLO del repositorio, por lo que lo que se agrega es lo que se ve,
            // sin importar qué implementación esté configurada.
            var model = new HomeViewModel
            {
                Vehicles = _vehicleRepository.GetVehicles(),
                AvailableModels = _creators.Select(c => c.ModelName),
                // TempData evita pasar el error por la URL (?error=...).
                ErrorMessage = TempData[ErrorKey] as string
            };

            return View(model);
        }

        /// <summary>
        /// Acción genérica para agregar cualquier modelo usando su fábrica.
        /// Ejemplo: /Home/AddVehicle?model=Escape
        /// </summary>
        [HttpGet]
        public IActionResult AddVehicle(string model)
        {
            var creator = _creators.FirstOrDefault(
                c => c.ModelName.Equals(model, StringComparison.OrdinalIgnoreCase));

            if (creator == null)
            {
                TempData[ErrorKey] = $"El modelo '{model}' no está disponible";
                return RedirectToAction(nameof(Index));
            }

            // Factory Method: el controlador no sabe qué clase concreta se crea.
            var vehicle = creator.Create();
            _vehicleRepository.AddVehicle(vehicle);
            _logger.LogInformation("Vehículo agregado: {Brand} {Model} ({Id})", vehicle.Brand, vehicle.Model, vehicle.ID);

            return RedirectToAction(nameof(Index));
        }

        // Rutas originales que se conservan por compatibilidad (los enlaces existentes
        // siguen funcionando). Delegan en AddVehicle para no duplicar lógica (DRY).
        [HttpGet]
        public IActionResult AddMustang() => AddVehicle("Mustang");

        [HttpGet]
        public IActionResult AddExplorer() => AddVehicle("Explorer");

        [HttpGet]
        public IActionResult StartEngine(string id) => ExecuteOnVehicle(id, v => v.StartEngine());

        [HttpGet]
        public IActionResult AddGas(string id) => ExecuteOnVehicle(id, v => v.AddGas());

        [HttpGet]
        public IActionResult StopEngine(string id) => ExecuteOnVehicle(id, v => v.StopEngine());

        /// <summary>
        /// Método auxiliar que elimina el try/catch repetido en StartEngine, AddGas y
        /// StopEngine (DRY). Busca el vehículo, ejecuta la acción y, si algo falla,
        /// guarda el mensaje para mostrarlo en la página principal.
        /// </summary>
        private IActionResult ExecuteOnVehicle(string id, Action<Vehicle> action)
        {
            var vehicle = _vehicleRepository.Find(id);
            if (vehicle == null)
            {
                // Antes: NullReferenceException cuando el ID no existía.
                TempData[ErrorKey] = "Vehículo no encontrado";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                action(vehicle);
            }
            catch (InvalidOperationException ex)
            {
                // Errores de negocio esperados (motor ya encendido, tanque lleno, etc.).
                TempData[ErrorKey] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
