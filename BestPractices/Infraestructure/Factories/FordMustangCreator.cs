using Best_Practices.ModelBuilders;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    /// <summary>
    /// Creador concreto (Factory Method): Ford Mustang.
    /// Usa el Builder; como Mustang/Ford/Red son los valores por defecto,
    /// igual se indican explícitamente para que la receta no dependa de los defaults.
    /// </summary>
    public class FordMustangCreator : Creator
    {
        public override string ModelName => "Mustang";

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
