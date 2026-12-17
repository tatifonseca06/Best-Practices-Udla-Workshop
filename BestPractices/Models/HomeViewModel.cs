using System.Collections.Generic;

namespace Best_Practices.Models
{
    /// <summary>
    /// Modelo de la vista Home. Solo transporta datos (no tiene lógica)
    /// y ya no depende del Singleton de infraestructura.
    /// </summary>
    public class HomeViewModel
    {
        /// <summary>Vehículos registrados.</summary>
        public IEnumerable<Vehicle> Vehicles { get; set; } = new List<Vehicle>();

        /// <summary>
        /// Modelos que se pueden agregar. Se generan a partir de las fábricas
        /// registradas, así la vista no se modifica al agregar un modelo nuevo.
        /// </summary>
        public IEnumerable<string> AvailableModels { get; set; } = new List<string>();

        /// <summary>Mensaje de error a mostrar (si existe).</summary>
        public string ErrorMessage { get; set; }
    }
}
