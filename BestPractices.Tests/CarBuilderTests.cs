using Best_Practices.ModelBuilders;

namespace BestPractices.Tests
{
    /// <summary>Pruebas del patrón Builder y de los valores por defecto.</summary>
    public class CarBuilderTests
    {
        [Fact]
        public void Build_WithoutSetters_UsesDefaults()
        {
            var car = new CarBuilder().Build();

            Assert.Equal(VehicleDefaults.Brand, car.Brand);
            Assert.Equal(VehicleDefaults.Model, car.Model);
            Assert.Equal(VehicleDefaults.Color, car.Color);
            Assert.Equal(DateTime.Now.Year, car.Year);
        }

        [Fact]
        public void Build_WithSetters_OverridesDefaults()
        {
            var car = new CarBuilder()
                .SetBrand("Chevrolet")
                .SetModel("Tahoe")
                .SetColor("Blue")
                .SetYear(2020)
                .Build();

            Assert.Equal("Chevrolet", car.Brand);
            Assert.Equal("Tahoe", car.Model);
            Assert.Equal("Blue", car.Color);
            Assert.Equal(2020, car.Year);
        }
    }
}
