using Best_Practices.ModelBuilders;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    /// <summary>
    /// Creador concreto (Factory Method): Ford Explorer de color negro.
    /// </summary>
    public class FordExplorerCreator : Creator
    {
        public override string ModelName => "Explorer";

        public override Vehicle Create()
        {
            return new CarBuilder()
                .SetBrand("Ford")
                .SetModel(ModelName)
                .SetColor("Black")
                .Build();
        }
    }
}
