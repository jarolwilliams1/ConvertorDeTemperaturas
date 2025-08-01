using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConvertorDeTemperaturas.Clases
{
    public class TemperaturaFahrenheit
    {

    
            public double fahrenheit { get; set; }

            //Conversión de Fahrenheit a Celsius
            public void TempeFahrenheitATempCelsius()
            {

                double resultado = (fahrenheit - 32) * 5 / 9;
                Console.WriteLine($"su temperatura en Celsius es: {resultado}");
            }
        }
    }


