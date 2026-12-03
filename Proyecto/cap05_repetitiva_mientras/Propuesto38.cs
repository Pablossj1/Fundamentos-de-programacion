/// <summary>
/// Propuesto 38: Dado un rango de números (a y b), determine cuántos números capicúa hay.
/// </summary>
using System;

namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
    public class Propuesto38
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
                if (num >= 0)
                {
                    int temp = num;
                    int inv = 0;
                    while (temp > 0)
                    {
                        inv = inv * 10 + (temp % 10);
                        temp /= 10;
                    }
                    if (inv == num) cantidad++;
                }
                num++;
            }

            Console.WriteLine($"\nCantidad de numeros capicua en [{a}, {b}]: {cantidad}");
        }
    }
}
