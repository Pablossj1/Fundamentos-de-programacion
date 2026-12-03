/// <summary>
/// Propuesto 40: Dados 2 números, obtener el MCD (máximo común divisor) usando el método de factorización simultánea.
/// </summary>
using System;

namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
    public class Propuesto40
    {
        public static void Main(string[] args)
        {
            Console.Write("Primer numero: ");
            int a = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Segundo numero: ");
            int b = int.Parse(Console.ReadLine() ?? "0");

            int x = Math.Abs(a);
            int y = Math.Abs(b);
            int mcd;

            if (x == 0)
            {
                mcd = y;
            }
            else if (y == 0)
            {
                mcd = x;
            }
            else
            {
                mcd = 1;
                int d = 2;
                while (d <= x && d <= y)
                {
                    if (x % d == 0 && y % d == 0)
                    {
                        mcd *= d;
                        x /= d;
                        y /= d;
                    }
                    else
                    {
                        d++;
                    }
                }
            }

            Console.WriteLine($"\nMCD (Factorizacion simultanea): {mcd}");
        }
    }
}
