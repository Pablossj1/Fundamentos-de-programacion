/// <summary>
/// Propuesto 39: Dados 2 números, obtener el MCD (máximo común divisor) usando el método de Euclides (divisiones sucesivas).
/// </summary>
using System;

namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
    public class Propuesto39
    {
        public static void Main(string[] args)
        {
            Console.Write("Primer numero: ");
            int a = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Segundo numero: ");
            int b = int.Parse(Console.ReadLine() ?? "0");

            int x = Math.Abs(a);
            int y = Math.Abs(b);
            while (y != 0)
            {
                int r = x % y;
                x = y;
                y = r;
            }

            Console.WriteLine($"\nMCD (Euclides): {x}");
        }
    }
}
