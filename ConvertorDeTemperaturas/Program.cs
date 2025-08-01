using System;
using ConvertorDeTemperaturas.Clases;

namespace Poo
{
    

  

    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Bienvenido al convertor de temperaturas");
            Console.WriteLine("1. Convertir de Fahrenheit a Celsius");
            Console.WriteLine("2. Convertir de Celsius a Fahrenheit");
            Console.Write("Seleccione una opción (1 o 2): ");
            int opcion = Convert.ToInt32(Console.ReadLine());
            Console.Clear();

            switch (opcion)
            {
                case 1:
                    TemperaturaFahrenheit temperaturaFahrenheit = new TemperaturaFahrenheit();

                    Console.Write("ingrese la temperatura Fahrenheit que desea convertirla a Celsius: ");
                    temperaturaFahrenheit.fahrenheit = Convert.ToDouble(Console.ReadLine());

                    temperaturaFahrenheit.TempeFahrenheitATempCelsius();

                    break;


                case 2:

                    TemperaturaCelsius temperaturaCelsius = new TemperaturaCelsius();

                    Console.Write("ingrese la temperatura Celsius que desea convertirla a Fahrenheit: ");
                    temperaturaCelsius.celsius = Convert.ToInt32(Console.ReadLine());

                    temperaturaCelsius.TempCelsiusATempeFahrenheit();
                    break;

                default:
                    Console.WriteLine("opcion no valida, vuelva a intentarlo...");
                    break;

            }
           

        }

    }
  
        }
    


