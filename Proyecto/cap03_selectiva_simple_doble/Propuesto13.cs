/// <summary>
/// Propuesto 13: Determinar si dos números son iguales o diferentes
/// </summary>
using System;

namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
    public class Propuesto13
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese el primer número: ");
            double a = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el segundo número: ");
            double b = double.Parse(Console.ReadLine() ?? "0");
            if (a == b)
            {
                Console.WriteLine("Los números son iguales.");
            }
            else
            {
                Console.WriteLine("Los números son diferentes.");
            }
        }
    }
}
