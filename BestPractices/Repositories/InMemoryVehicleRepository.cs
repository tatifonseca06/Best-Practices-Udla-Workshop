using Best_Practices.Infraestructure.Singletons;
using Best_Practices.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Best_Practices.Repositories
{
    /// <summary>
    /// Implementación EN MEMORIA del repositorio (antes "MyVehiclesRepository";
    /// se renombró para que el nombre diga qué hace).
    ///
    /// Permite probar toda la funcionalidad sin base de datos, tal como solicitó el
    /// equipo de BD. Guarda los datos en el Singleton VehicleCollection, por lo que
    /// persisten mientras la aplicación esté en ejecución.
    /// </summary>
    public class InMemoryVehicleRepository : IVehicleRepository
    {
        private readonly VehicleCollection _memoryCollection;

        public InMemoryVehicleRepository()
        {
            _memoryCollection = VehicleCollection.Instance;
        }

        public void AddVehicle(Vehicle vehicle)
        {
            // Validación de entrada (fail fast).
            if (vehicle == null)
            {
                throw new ArgumentNullException(nameof(vehicle));
            }

            // List<T> no es thread-safe: se sincroniza la escritura.
            lock (_memoryCollection.SyncRoot)
            {
                _memoryCollection.Vehicles.Add(vehicle);
            }
        }

        public Vehicle Find(string id)
        {
            // Antes: new Guid(id) lanzaba FormatException con un ID inválido o vacío.
            if (!Guid.TryParse(id, out var guid))
            {
                return null;
            }

            lock (_memoryCollection.SyncRoot)
            {
                return _memoryCollection.Vehicles.FirstOrDefault(v => v.ID == guid);
            }
        }

        public bool UpdateVehicle(Vehicle vehicle)
        {
            if (vehicle == null)
            {
                throw new ArgumentNullException(nameof(vehicle));
            }

            lock (_memoryCollection.SyncRoot)
            {
                // Se busca por ID; si no existe no se inserta (Update no es Create).
                var existing = _memoryCollection.Vehicles.FirstOrDefault(v => v.ID == vehicle.ID);
                if (existing == null)
                {
                    return false;
                }

                // Se reemplaza el registro guardado por la versión recibida.
                _memoryCollection.Vehicles.Remove(existing);
                _memoryCollection.Vehicles.Add(vehicle);
                return true;
            }
        }

        public bool DeleteVehicle(string id)
        {
            if (!Guid.TryParse(id, out var guid))
            {
                return false;
            }

            lock (_memoryCollection.SyncRoot)
            {
                var existing = _memoryCollection.Vehicles.FirstOrDefault(v => v.ID == guid);
                return existing != null && _memoryCollection.Vehicles.Remove(existing);
            }
        }

        public ICollection<Vehicle> GetVehicles()
        {
            // Se devuelve una copia para que nadie modifique la colección interna
            // sin pasar por el repositorio, y para iterar sin conflictos de concurrencia.
            lock (_memoryCollection.SyncRoot)
            {
                // Se ordena por fecha de creación porque Update reemplaza el registro
                // y la tabla no debe "saltar" de posición.
                return _memoryCollection.Vehicles.OrderBy(v => v.CreatedAt).ToList();
            }
        }
    }
}
