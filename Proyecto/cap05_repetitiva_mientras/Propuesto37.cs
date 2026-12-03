/// <summary>
/// Propuesto 37: Dado un rango de números (a y b), determine cuántos números primos contiene.
/// </summary>
using System;

namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
    public class Propuesto37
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

            int cantidad = 0;
            int num = a;
            while (num <= b)
            {
                if (num >= 2)
                {
                    bool esPrimo = true;
                    int d = 2;
                    while (d * d <= num && esPrimo)
                    {
                        if (num % d == 0)
                        {
                            esPrimo = false;
                        }
                        d++;
                    }
                    if (esPrimo) cantidad++;
                }
                num++;
            }

            Console.WriteLine($"\nCantidad de numeros primos en [{a}, {b}]: {cantidad}");
        }
    }
}
