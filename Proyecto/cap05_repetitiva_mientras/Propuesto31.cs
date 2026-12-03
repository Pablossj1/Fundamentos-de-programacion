/// <summary>
/// Propuesto 31: Obtener el factorial de un número (1 * 2 * ... * N) usando Mientras.
/// </summary>
using System;

namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
    public class Propuesto31
    {
        public static void Main(string[] args)
        {
            Console.Write("Numero N: ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            if (n < 0)
            {
                Console.WriteLine("\nEl factorial no esta definido para numeros negativos.");
            }
            else
            {
                long fact = 1;
                int i = 1;
                while (i <= n)
                {
                    fact *= i;
                    i++;
                }
                Console.WriteLine($"\nFactorial de {n}: {fact}");
            }
        }
    }
}
