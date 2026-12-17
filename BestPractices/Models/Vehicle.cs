using System;

namespace Best_Practices.Models
{
    /// <summary>
    /// Clase base abstracta de todos los vehículos.
    /// Contiene el estado común (identidad, datos descriptivos, combustible) y el
    /// comportamiento compartido (encender/apagar motor y cargar combustible).
    ///
    /// Principios aplicados:
    ///  - LSP: Car y Motocycle pueden usarse en cualquier lugar donde se espere un Vehicle.
    ///  - OCP: las subclases solo sobrescriben lo que cambia (por ejemplo, Tires).
    ///  - Encapsulamiento: el estado del motor es privado y solo cambia por métodos.
    /// </summary>
    public abstract class Vehicle : IVehicle
    {
        #region Constantes

        /// <summary>Cantidad de galones que se agregan cada vez que se llama a AddGas.</summary>
        private const double GasIncrement = 0.1;

        #endregion

        #region Campos privados

        // Antes era una "propiedad privada" con get/set; un campo es suficiente y más claro.
        private bool _isEngineOn;

        #endregion

        #region Propiedades

        /// <summary>Identificador único. Solo lectura: se asigna una única vez en el constructor.</summary>
        public Guid ID { get; }

        /// <summary>Momento de creación; permite listar los vehículos en orden de alta.</summary>
        public DateTime CreatedAt { get; }

        public virtual int Tires { get; set; }
        public string Color { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public double Gas { get; private set; }
        public double FuelLimit { get; set; }

        // ---------------------------------------------------------------------
        // Propiedades "por defecto" solicitadas por negocio.
        // Sus valores iniciales NO se definen aquí, sino en VehicleDefaults
        // (fuente única de verdad) y se asignan a través del Builder.
        // Para el siguiente sprint, cada una de las 20 propiedades nuevas se
        // declara aquí como una propiedad simple, sin tocar el constructor.
        // ---------------------------------------------------------------------

        /// <summary>Año del vehículo. Por defecto, el año actual (ver VehicleDefaults).</summary>
        public int Year { get; set; }

        #endregion

        #region Constructores

        /// <summary>
        /// El constructor solo recibe los datos que identifican al vehículo.
        /// Las demás propiedades se asignan con el Builder, evitando el antipatrón
        /// "telescoping constructor" (constructores con decenas de parámetros).
        /// </summary>
        protected Vehicle(string color, string brand, string model, double fuelLimit = 10)
        {
            ID = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            Color = color;
            Brand = brand;
            Model = model;
            FuelLimit = fuelLimit;
        }

        #endregion

        #region Métodos

        /// <summary>
        /// Agrega combustible sin superar nunca el límite del tanque.
        /// Corrección: antes se validaba "Gas &lt;= FuelLimit" y luego se sumaba,
        /// por lo que el tanque podía quedar por encima del límite (10.1).
        /// </summary>
        public void AddGas()
        {
            if (Gas >= FuelLimit)
            {
                throw new InvalidOperationException("Tanque lleno");
            }

            // Se redondea para evitar errores de punto flotante (0.30000000000000004)
            // y se limita al máximo permitido.
            Gas = Math.Min(Math.Round(Gas + GasIncrement, 1), FuelLimit);
        }

        public void StartEngine()
        {
            if (_isEngineOn)
            {
                throw new InvalidOperationException("El motor ya está encendido");
            }
            if (NeedsGas())
            {
                throw new InvalidOperationException("No hay suficiente combustible. Debe ir a la gasolinera");
            }
            _isEngineOn = true;
        }

        public bool NeedsGas()
        {
            return Gas <= 0;
        }

        public bool IsEngineOn()
        {
            return _isEngineOn;
        }

        public void StopEngine()
        {
            if (!_isEngineOn)
            {
                throw new InvalidOperationException("El motor ya está apagado");
            }

            _isEngineOn = false;
        }

        #endregion
    }
}
