using Best_Practices.ModelBuilders;

namespace BestPractices.Tests
{
    /// <summary>Pruebas del comportamiento del vehículo (motor y combustible).</summary>
    public class VehicleTests
    {
        [Fact]
        public void AddGas_NeverExceedsFuelLimit()
        {
            var car = new CarBuilder().Build();

            while (car.Gas < car.FuelLimit)
            {
                car.AddGas();
            }

            Assert.Equal(car.FuelLimit, car.Gas);
            Assert.Throws<InvalidOperationException>(() => car.AddGas());
        }

        [Fact]
        public void StartEngine_WithoutGas_Throws()
        {
            var car = new CarBuilder().Build();

            Assert.Throws<InvalidOperationException>(() => car.StartEngine());
        }

        [Fact]
        public void StartAndStopEngine_WithGas_Works()
        {
            var car = new CarBuilder().Build();
            car.AddGas();

            car.StartEngine();
            Assert.True(car.IsEngineOn());

            car.StopEngine();
            Assert.False(car.IsEngineOn());
        }
    }
}
