using Best_Practices.Models;
using System;
using System.Collections.Generic;

namespace Best_Practices.Repositories
{
    /// <summary>
    /// Implementación del repositorio con BASE DE DATOS.
    ///
    /// Queda pendiente hasta que el equipo de BD entregue el esquema. Cuando esté
    /// listo, se implementan estos métodos (por ejemplo con Entity Framework Core) y
    /// se cambia "Persistence:Provider" a "Database" en appsettings.json.
    /// Ningún otro archivo de la aplicación necesita cambiar.
    /// </summary>
    public class DBVehicleRepository : IVehicleRepository
    {
        public void AddVehicle(Vehicle vehicle)
        {
            throw new NotImplementedException("Pendiente: el esquema de base de datos aún no está listo.");
        }

        public Vehicle Find(string id)
        {
            throw new NotImplementedException("Pendiente: el esquema de base de datos aún no está listo.");
        }

        public bool UpdateVehicle(Vehicle vehicle)
        {
            throw new NotImplementedException("Pendiente: el esquema de base de datos aún no está listo.");
        }

        public bool DeleteVehicle(string id)
        {
            throw new NotImplementedException("Pendiente: el esquema de base de datos aún no está listo.");
        }

        public ICollection<Vehicle> GetVehicles()
        {
            throw new NotImplementedException("Pendiente: el esquema de base de datos aún no está listo.");
        }
    }
}
