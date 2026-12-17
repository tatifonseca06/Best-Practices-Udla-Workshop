using System;

namespace Best_Practices.ModelBuilders
{
    /// <summary>
    /// Fuente única de verdad (Single Source of Truth) para los valores por defecto
    /// de un vehículo.
    ///
    /// ¿Por qué existe esta clase?
    /// Negocio pidió el año actual y anunció 20 propiedades por defecto más para el
    /// próximo sprint. Si los valores por defecto se dispersan en el Builder, en los
    /// constructores y en las fábricas, cada propiedad nueva obliga a tocar muchas
    /// clases. Centralizándolos aquí, agregar una propiedad por defecto requiere:
    ///   1. Declarar la propiedad en <see cref="Models.Vehicle"/>.
    ///   2. Agregar su valor por defecto en esta clase.
    ///   3. (Opcional) Agregar un método SetXxx en el Builder si se debe poder personalizar.
    /// Las fábricas (Factory Method), el controlador y las vistas NO cambian.
    /// </summary>
    public static class VehicleDefaults
    {
        public const string Brand = "Ford";
        public const string Model = "Mustang";
        public const string Color = "Red";

        /// <summary>
        /// Año por defecto: el año actual. Es una propiedad (no una constante) porque
        /// se calcula en el momento en que se construye el vehículo.
        /// </summary>
        public static int Year => DateTime.Now.Year;

        // TODO (siguiente sprint): agregar aquí las 20 propiedades por defecto
        // solicitadas por negocio, por ejemplo:
        // public const string Transmission = "Automatic";
        // public const int Doors = 4;
    }
}
