using Best_Practices.Models;
using System;
using System.Collections.Generic;

namespace Best_Practices.Infraestructure.Singletons
{
    /// <summary>
    /// Patrón SINGLETON: almacén en memoria compartido por toda la aplicación.
    ///
    /// Correcciones respecto a la versión original:
    ///  - El constructor era público, por lo que cualquiera podía hacer
    ///    "new VehicleCollection()" y romper el Singleton. Ahora es privado.
    ///  - La inicialización "if (_instance == null)" no era segura con varios hilos
    ///    (ASP.NET atiende peticiones en paralelo) y podía crear dos instancias.
    ///    Ahora se usa Lazy&lt;T&gt;, que es thread-safe por defecto.
    ///  - La lista ya no tiene setter público, para que nadie la reemplace.
    ///  - Se expone un objeto de bloqueo (SyncRoot) para sincronizar el acceso a la lista.
    ///
    /// Nota: ningún controlador debe usar esta clase directamente; el acceso
    /// se hace a través de IVehicleRepository (InMemoryVehicleRepository).
    /// </summary>
    public sealed class VehicleCollection
    {
        private static readonly Lazy<VehicleCollection> _instance =
            new Lazy<VehicleCollection>(() => new VehicleCollection());

        /// <summary>Única instancia de la colección.</summary>
        public static VehicleCollection Instance => _instance.Value;

        /// <summary>Objeto usado para sincronizar lecturas/escrituras concurrentes.</summary>
        public object SyncRoot { get; } = new object();

        /// <summary>Vehículos almacenados en memoria.</summary>
        public ICollection<Vehicle> Vehicles { get; }

        // Constructor privado: nadie fuera de esta clase puede crear instancias.
        private VehicleCollection()
        {
            Vehicles = new List<Vehicle>();
        }
    }
}
