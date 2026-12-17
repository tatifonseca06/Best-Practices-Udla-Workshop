using Best_Practices.Models;

namespace Best_Practices.ModelBuilders
{
    /// <summary>
    /// Patrón BUILDER (creacional).
    ///
    /// Construye un <see cref="Car"/> paso a paso con una interfaz fluida
    /// (SetX(...).SetY(...).Build()). Cada atributo arranca con el valor definido en
    /// <see cref="VehicleDefaults"/>, de modo que quien use el Builder solo indica lo
    /// que es diferente del valor por defecto.
    ///
    /// Ventajas frente a un constructor con muchos parámetros:
    ///  - Agregar una propiedad nueva no rompe a los clientes existentes.
    ///  - El código cliente es legible: se ve qué valor corresponde a qué propiedad.
    /// </summary>
    public class CarBuilder
    {
        // Estado intermedio del objeto en construcción, inicializado con los valores por defecto.
        private string _brand = VehicleDefaults.Brand;
        private string _model = VehicleDefaults.Model;
        private string _color = VehicleDefaults.Color;
        private int _year = VehicleDefaults.Year;

        public CarBuilder SetBrand(string brand)
        {
            _brand = brand;
            return this; // Retornar "this" permite encadenar llamadas (interfaz fluida).
        }

        public CarBuilder SetModel(string model)
        {
            _model = model;
            return this;
        }

        public CarBuilder SetColor(string color)
        {
            _color = color;
            return this;
        }

        public CarBuilder SetYear(int year)
        {
            _year = year;
            return this;
        }

        /// <summary>
        /// Crea el producto final. Cada llamada devuelve una instancia nueva
        /// (con un ID nuevo), por lo que el mismo Builder puede reutilizarse.
        /// </summary>
        public Car Build()
        {
            return new Car(_color, _brand, _model)
            {
                Year = _year
                // Siguiente sprint: asignar aquí las nuevas propiedades por defecto.
            };
        }
    }
}
