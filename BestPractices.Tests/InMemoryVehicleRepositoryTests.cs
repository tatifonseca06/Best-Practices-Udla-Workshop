using Best_Practices.ModelBuilders;
using Best_Practices.Repositories;

namespace BestPractices.Tests
{
    /// <summary>
    /// Pruebas del repositorio en memoria: demuestran que la funcionalidad se puede
    /// probar sin base de datos (requerimiento del equipo de BD).
    /// </summary>
    public class InMemoryVehicleRepositoryTests
    {
        private readonly IVehicleRepository _repository = new InMemoryVehicleRepository();

        [Fact]
        public void AddVehicle_ThenFind_ReturnsSameVehicle()
        {
            var car = new CarBuilder().SetModel("Escape").Build();

            _repository.AddVehicle(car);

            Assert.Same(car, _repository.Find(car.ID.ToString()));
            Assert.Contains(car, _repository.GetVehicles());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("no-es-un-guid")]
        public void Find_WithInvalidId_ReturnsNull(string? id)
        {
            Assert.Null(_repository.Find(id!));
        }

        [Fact]
        public void Find_WithUnknownId_ReturnsNull()
        {
            Assert.Null(_repository.Find(Guid.NewGuid().ToString()));
        }

        [Fact]
        public void AddVehicle_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _repository.AddVehicle(null!));
        }
    }
}
