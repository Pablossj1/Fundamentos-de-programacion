/// <summary>
/// Propuesto 1: Suma y resta de dos números enteros
/// </summary>
using System;

namespace FundamentosProgramacion.cap02_secuencial
{
    public class Propuesto01
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese el primer número entero (a): ");
            int a = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el segundo número entero (b): ");
            int b = int.Parse(Console.ReadLine() ?? "0");
            int suma = a + b;
            int resta = a - b;
            Console.WriteLine($"a + b = {suma}");
            Console.WriteLine($"a - b = {resta}");
        }
    }
}
