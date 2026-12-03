/// <summary>
/// Propuesto 18: Comparar dos números enteros a y b
/// </summary>
using System;

namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
    public class Propuesto18
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese el primer número entero (a): ");
            int a = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el segundo número entero (b): ");
            int b = int.Parse(Console.ReadLine() ?? "0");
            if (a > b)
            {
                Console.WriteLine("a es mayor que b");
            }
            else if (b > a)
            {
                Console.WriteLine("b es mayor que a");
            }
            else
            {
                Console.WriteLine("a es igual a b");
            }
        }
    }
}
