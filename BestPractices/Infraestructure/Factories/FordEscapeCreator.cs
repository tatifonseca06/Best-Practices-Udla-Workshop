using Best_Practices.ModelBuilders;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    /// <summary>
    /// Creador concreto (Factory Method): NUEVO modelo Ford Escape.
    ///   - Color: Red
    ///   - Marca: Ford
    ///   - Modelo: Escape
    ///
    /// Demuestra el principio Abierto/Cerrado: para incorporar este modelo solo se
    /// creó esta clase y se registró en ServicesConfiguration. El controlador y la
    /// vista no se modificaron.
    /// </summary>
    public class FordEscapeCreator : Creator
    {
        public override string ModelName => "Escape";

        public override Vehicle Create()
        {
            return new CarBuilder()
                .SetBrand("Ford")
                .SetModel(ModelName)
                .SetColor("Red")
                .Build();
        }
    }
}
