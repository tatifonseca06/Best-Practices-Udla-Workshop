using Best_Practices.Models;
using System.Collections.Generic;

namespace Best_Practices.Repositories
{
    /// <summary>
    /// Patrón REPOSITORY: abstracción del almacenamiento de vehículos con las
    /// operaciones CRUD completas (Create, Read, Update, Delete).
    ///
    /// El controlador solo conoce esta interfaz (DIP), por lo que se puede trabajar
    /// con una implementación en memoria mientras el esquema de base de datos no está
    /// listo y cambiar luego a <see cref="DBVehicleRepository"/> sin tocar el
    /// controlador: solo se cambia la configuración (appsettings.json).
    /// </summary>
    public interface IVehicleRepository
    {
        /// <summary>READ: devuelve todos los vehículos registrados.</summary>
        ICollection<Vehicle> GetVehicles();

        /// <summary>CREATE: registra un vehículo nuevo.</summary>
        void AddVehicle(Vehicle vehicle);

        /// <summary>
        /// READ: busca un vehículo por su ID. Devuelve null si el ID no es válido
        /// o si no existe (en lugar de lanzar una excepción inesperada).
        /// </summary>
        Vehicle Find(string id);

        /// <summary>
        /// UPDATE: guarda los cambios de un vehículo existente.
        /// Devuelve false si el vehículo no existe (nunca inserta uno nuevo).
        /// Se llama de forma explícita después de modificar un vehículo, para que
        /// el mismo flujo funcione cuando la persistencia sea una base de datos.
        /// </summary>
        bool UpdateVehicle(Vehicle vehicle);

        /// <summary>DELETE: elimina un vehículo. Devuelve false si no existe.</summary>
        bool DeleteVehicle(string id);
    }
}
