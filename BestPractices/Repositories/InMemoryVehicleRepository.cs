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

        public ICollection<Vehicle> GetVehicles()
        {
            // Se devuelve una copia para que nadie modifique la colección interna
            // sin pasar por el repositorio, y para iterar sin conflictos de concurrencia.
            lock (_memoryCollection.SyncRoot)
            {
                return _memoryCollection.Vehicles.ToList();
            }
        }
    }
}
