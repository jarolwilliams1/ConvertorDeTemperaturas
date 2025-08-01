using System;

public class Class1
{
	public Class1()
	{


          public class TemperaturaCelsius
    {
        public int celsius { get; set; }

        // Conversión de Celsius a Fahrenheit
        public void TempCelsiusATempeFahrenheit()
        {
            int c = celsius * 9;
            int c1 = c / 5;
            int resultado = c1 + 32;
            double celsiusResultado = resultado;

            Console.WriteLine($"su temperatura en Celsius es {celsiusResultado}");

        }

    }


}
}
