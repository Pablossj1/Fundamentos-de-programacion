/// <summary>
/// Propuesto 9: Área y perímetro de un rectángulo
/// </summary>
using System;

namespace FundamentosProgramacion.cap02_secuencial
{
    public class Propuesto09
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese la base del rectángulo: ");
            double baseRect = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese la altura del rectángulo: ");
            double altura = double.Parse(Console.ReadLine() ?? "0");
            double area = baseRect * altura;
            double perimetro = 2.0 * (baseRect + altura);
            Console.WriteLine($"Área: {area:F2}");
            Console.WriteLine($"Perímetro: {perimetro:F2}");
        }
    }
}
