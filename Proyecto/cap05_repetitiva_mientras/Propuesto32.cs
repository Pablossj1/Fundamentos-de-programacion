/// <summary>
/// Propuesto 32: Dado un rango de números enteros (a y b), obtener la cantidad de números pares e impares que contiene el rango, sin considerar los múltiplos de 5.
/// </summary>
using System;

namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
    public class Propuesto32
    {
        public static void Main(string[] args)
        {
            Console.Write("Inicio del rango (a): ");
            int a = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Fin del rango (b): ");
            int b = int.Parse(Console.ReadLine() ?? "0");
            if (a > b)
            {
                int temp = a;
                a = b;
                b = temp;
            }

            int pares = 0, impares = 0;
            int i = a;
            while (i <= b)
            {
                if (i % 5 != 0)
                {
                    if (i % 2 == 0) pares++;
                    else impares++;
                }
                i++;
            }

            Console.WriteLine($"\nCantidad de pares (sin multiplos de 5): {pares}");
            Console.WriteLine($"Cantidad de impares (sin multiplos de 5): {impares}");
        }
    }
}
