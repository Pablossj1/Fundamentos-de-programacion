/// <summary>
/// Propuesto 34: Dado un número entero, determinar cuántos dígitos 0 contiene.
/// </summary>
using System;

namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
    public class Propuesto34
    {
        public static void Main(string[] args)
        {
            Console.Write("Numero entero: ");
            long n = long.Parse(Console.ReadLine() ?? "0");
            long temp = Math.Abs(n);
            int ceros = 0;
            if (temp == 0)
            {
                ceros = 1;
            }
            else
            {
                while (temp > 0)
                {
                    if (temp % 10 == 0) ceros++;
                    temp /= 10;
                }
            }
            Console.WriteLine($"\nCantidad de digitos 0: {ceros}");
        }
    }
}
