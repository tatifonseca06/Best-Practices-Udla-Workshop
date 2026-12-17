namespace Best_Practices.Models
{
    /// <summary>
    /// Automóvil: un vehículo de 4 llantas.
    /// Se recomienda crearlo mediante <see cref="ModelBuilders.CarBuilder"/> para que
    /// reciba los valores por defecto (año actual, etc.).
    /// </summary>
    public class Car : Vehicle
    {
        public override int Tires { get => 4; }

        public Car(string color, string brand, string model) : base(color, brand, model)
        {
        }
    }
}
