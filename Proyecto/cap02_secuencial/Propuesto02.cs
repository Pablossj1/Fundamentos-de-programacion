/// <summary>
/// Propuesto 2: Cantidad de números enteros incluidos entre dos enteros
/// </summary>
using System;

namespace FundamentosProgramacion.cap02_secuencial
{
    public class Propuesto02
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese el primer número entero (a): ");
            int a = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el segundo número entero (b): ");
            int b = int.Parse(Console.ReadLine() ?? "0");
            int cantidad = (a != b) ? Math.Abs(b - a) - 1 : 0;
            Console.WriteLine($"Cantidad de números enteros incluidos entre {a} y {b}: {cantidad}");
        }
    }
}
