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
        public void UpdateVehicle_Existing_SavesChanges()
        {
            var car = new CarBuilder().Build();
            _repository.AddVehicle(car);

            car.AddGas();
            var updated = _repository.UpdateVehicle(car);

            Assert.True(updated);
            Assert.Equal(0.1, _repository.Find(car.ID.ToString()).Gas);
        }

        [Fact]
        public void UpdateVehicle_NotRegistered_ReturnsFalseAndDoesNotInsert()
        {
            var car = new CarBuilder().Build();

            Assert.False(_repository.UpdateVehicle(car));
            Assert.Null(_repository.Find(car.ID.ToString()));
        }

        [Fact]
        public void DeleteVehicle_Existing_RemovesIt()
        {
            var car = new CarBuilder().Build();
            _repository.AddVehicle(car);

            Assert.True(_repository.DeleteVehicle(car.ID.ToString()));
            Assert.Null(_repository.Find(car.ID.ToString()));
        }

        [Theory]
        [InlineData("no-es-un-guid")]
        [InlineData("00000000-0000-0000-0000-000000000000")]
        public void DeleteVehicle_InvalidOrUnknown_ReturnsFalse(string id)
        {
            Assert.False(_repository.DeleteVehicle(id));
        }

        [Fact]
        public void AddVehicle_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _repository.AddVehicle(null!));
        }
    }
}
