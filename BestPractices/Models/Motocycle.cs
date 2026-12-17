namespace Best_Practices.Models
{
    /// <summary>
    /// Motocicleta: un vehículo de 2 llantas con un tanque más pequeño (5 galones).
    /// </summary>
    public class Motocycle : Vehicle
    {
        public override int Tires { get => 2; }

        public Motocycle(string color, string brand, string model) : base(color, brand, model, 5)
        {
        }
    }
}
