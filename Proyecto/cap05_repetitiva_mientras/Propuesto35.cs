/// <summary>
/// Propuesto 35: Se requiere saber si existe un determinado dígito en un número dado.
/// </summary>
using System;

namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
    public class Propuesto35
    {
        public static void Main(string[] args)
        {
            Console.Write("Numero entero: ");
            long n = long.Parse(Console.ReadLine() ?? "0");
            Console.Write("Digito a buscar (0-9): ");
            int d = int.Parse(Console.ReadLine() ?? "0");

            long temp = Math.Abs(n);
            bool existe = false;
            if (temp == 0)
            {
                existe = (d == 0);
            }
            else
            {
                while (temp > 0 && !existe)
                {
                    if (temp % 10 == d)
                    {
                        existe = true;
                    }
                    temp /= 10;
                }
            }

            if (existe)
                Console.WriteLine($"\nEl digito {d} SI existe en el numero {n}.");
            else
                Console.WriteLine($"\nEl digito {d} NO existe en el numero {n}.");
        }
    }
}
