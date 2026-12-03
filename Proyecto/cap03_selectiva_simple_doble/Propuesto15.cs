/// <summary>
/// Propuesto 15: Ordenar tres números enteros en forma ascendente y descendente
/// </summary>
using System;

namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
    public class Propuesto15
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese el primer número entero: ");
            int a = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el segundo número entero: ");
            int b = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el tercer número entero: ");
            int c = int.Parse(Console.ReadLine() ?? "0");
            int temp;
            if (a > b) { temp = a; a = b; b = temp; }
            if (a > c) { temp = a; a = c; c = temp; }
            if (b > c) { temp = b; b = c; c = temp; }
            Console.WriteLine($"Ascendente: {a}, {b}, {c}");
            Console.WriteLine($"Descendente: {c}, {b}, {a}");
        }
    }
}
