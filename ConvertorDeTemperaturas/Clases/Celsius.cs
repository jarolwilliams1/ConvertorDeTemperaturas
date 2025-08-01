using System;

namespace ConvertorDeTemperaturas.Clases
{

    public class TemperaturaCelsius
    {
        public int celsius { get; set; }

        // Conversión de Celsius a Fahrenheit
        public void TempCelsiusATempeFahrenheit()
        {

            int resultado = (celsius * 9) / 5 + 32;
            Console.WriteLine($"su temperatura en Fahrenheit es: {resultado}");

        }

    }

}
