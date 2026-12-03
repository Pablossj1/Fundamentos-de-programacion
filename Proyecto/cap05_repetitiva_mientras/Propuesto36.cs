/// <summary>
/// Propuesto 36: Dado un número entero, determinar cuál es el porcentaje de dígitos pares, impares y neutros (0).
/// </summary>
using System;

namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
    public class Propuesto36
    {
        public static void Main(string[] args)
        {
            Console.Write("Numero entero: ");
            long n = long.Parse(Console.ReadLine() ?? "0");
            long temp = Math.Abs(n);
            int pares = 0, impares = 0, neutros = 0;

            if (temp == 0)
            {
                neutros = 1;
            }
            else
            {
                while (temp > 0)
                {
                    int dig = (int)(temp % 10);
                    if (dig == 0) neutros++;
                    else if (dig % 2 == 0) pares++;
                    else impares++;
                    temp /= 10;
                }
            }

            int total = pares + impares + neutros;
            Console.WriteLine($"\nPorcentaje de digitos pares: {pares * 100.0 / total:F2}%");
            Console.WriteLine($"Porcentaje de digitos impares: {impares * 100.0 / total:F2}%");
            Console.WriteLine($"Porcentaje de digitos neutros (0): {neutros * 100.0 / total:F2}%");
        }
    }
}
