/// <summary>
/// Propuesto 6: Área y perímetro de un cuadrado
/// </summary>
using System;

namespace FundamentosProgramacion.cap02_secuencial
{
    public class Propuesto06
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese el lado del cuadrado: ");
            double lado = double.Parse(Console.ReadLine() ?? "0");
            double area = lado * lado;
            double perimetro = 4.0 * lado;
            Console.WriteLine($"Área: {area:F2}");
            Console.WriteLine($"Perímetro: {perimetro:F2}");
        }
    }
}
