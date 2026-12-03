/// <summary>
/// Propuesto 8: Convertir grados Fahrenheit a Celsius y Kelvin
/// </summary>
using System;

namespace FundamentosProgramacion.cap02_secuencial
{
    public class Propuesto08
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese la temperatura en grados Fahrenheit: ");
            double f = double.Parse(Console.ReadLine() ?? "0");
            double c = (f - 32.0) * 5.0 / 9.0;
            double k = c + 273.15;
            Console.WriteLine($"Celsius: {c:F2} °C");
            Console.WriteLine($"Kelvin: {k:F2} K");
        }
    }
}
