using Best_Practices.Models;
using System.Collections.Generic;

namespace Best_Practices.Repositories
{
    /// <summary>
    /// Patrón REPOSITORY: abstracción del almacenamiento de vehículos.
    ///
    /// El controlador solo conoce esta interfaz (DIP), por lo que se puede trabajar
    /// con una implementación en memoria mientras el esquema de base de datos no está
    /// listo y cambiar luego a <see cref="DBVehicleRepository"/> sin tocar el
    /// controlador: solo se cambia la configuración (appsettings.json).
    /// </summary>
    public interface IVehicleRepository
    {
        /// <summary>Devuelve todos los vehículos registrados.</summary>
        ICollection<Vehicle> GetVehicles();

        /// <summary>Registra un vehículo nuevo.</summary>
        void AddVehicle(Vehicle vehicle);

        /// <summary>
        /// Busca un vehículo por su ID. Devuelve null si el ID no es válido
        /// o si no existe (en lugar de lanzar una excepción inesperada).
        /// </summary>
        Vehicle Find(string id);
    }
}
