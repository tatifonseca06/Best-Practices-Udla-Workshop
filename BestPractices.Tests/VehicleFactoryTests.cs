using Best_Practices.Infraestructure.Factories;
using Best_Practices.Models;

namespace BestPractices.Tests
{
    /// <summary>
    /// Pruebas del patrón Factory Method: cada creador concreto debe producir
    /// el modelo correcto, con sus valores y el año actual por defecto.
    /// </summary>
    public class VehicleFactoryTests
    {
        [Theory]
        [InlineData(typeof(FordMustangCreator), "Ford", "Mustang", "Red")]
        [InlineData(typeof(FordExplorerCreator), "Ford", "Explorer", "Black")]
        [InlineData(typeof(FordEscapeCreator), "Ford", "Escape", "Red")]
        public void Create_ProducesExpectedModel(Type creatorType, string brand, string model, string color)
        {
            var creator = (Creator)Activator.CreateInstance(creatorType)!;

            var vehicle = creator.Create();

            Assert.IsType<Car>(vehicle);
            Assert.Equal(brand, vehicle.Brand);
            Assert.Equal(model, vehicle.Model);
            Assert.Equal(color, vehicle.Color);
            Assert.Equal(DateTime.Now.Year, vehicle.Year);
            Assert.Equal(model, creator.ModelName);
        }

        [Fact]
        public void Create_ReturnsNewInstanceEachTime()
        {
            var creator = new FordEscapeCreator();

            Assert.NotEqual(creator.Create().ID, creator.Create().ID);
        }
    }
}
