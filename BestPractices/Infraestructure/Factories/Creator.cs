using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    /// <summary>
    /// Patrón FACTORY METHOD (creacional) - "Creator" abstracto.
    ///
    /// Define el método fábrica <see cref="Create"/> que cada subclase concreta
    /// implementa para decidir qué vehículo crear. El código cliente (HomeController)
    /// trabaja solo con esta abstracción, nunca con las clases concretas.
    ///
    /// Principios aplicados:
    ///  - OCP: para agregar un modelo nuevo se crea una subclase nueva y se registra
    ///    en el contenedor de dependencias; no se modifica el controlador ni la vista.
    ///  - SRP: cada creador conoce la "receta" de un único modelo.
    ///  - DIP: el controlador depende de Creator (abstracción), no de FordEscapeCreator.
    /// </summary>
    public abstract class Creator
    {
        /// <summary>
        /// Nombre del modelo que produce esta fábrica. Se usa para seleccionarla
        /// desde la vista (/Home/AddVehicle?model=Escape) y para generar los botones.
        /// </summary>
        public abstract string ModelName { get; }

        /// <summary>Método fábrica: crea un vehículo nuevo del modelo correspondiente.</summary>
        public abstract Vehicle Create();
    }
}
