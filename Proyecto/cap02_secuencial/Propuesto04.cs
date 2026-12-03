/// <summary>
/// Propuesto 4: Calcular c y d mediante fórmulas algebraicas
/// </summary>
using System;

namespace FundamentosProgramacion.cap02_secuencial
{
    public class Propuesto04
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese el valor de a: ");
            double a = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el valor de b: ");
            double b = double.Parse(Console.ReadLine() ?? "0");
            double denom = Math.Pow(a, 2) - Math.Pow(b, 2);
            if (denom == 0.0)
            {
                Console.WriteLine("Error: a^2 - b^2 no puede ser cero.");
                return;
            }
            double c = (4.0 * Math.Pow(a, 4) + 3.0 * b * a + Math.Pow(b, 2)) / denom;
            double d = (3.0 * Math.Pow(c, 2) + a + b) / 4.0;
            Console.WriteLine($"c = {c:F4}");
            Console.WriteLine($"d = {d:F4}");
        }
    }
}
