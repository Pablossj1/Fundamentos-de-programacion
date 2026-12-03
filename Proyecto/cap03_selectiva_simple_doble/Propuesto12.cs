/// <summary>
/// Propuesto 12: Devolver el número menor de dos números enteros
/// </summary>
using System;

namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
    public class Propuesto12
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese el primer número entero: ");
            int a = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el segundo número entero: ");
            int b = int.Parse(Console.ReadLine() ?? "0");
            int menor = (a < b) ? a : b;
            Console.WriteLine($"El número menor es: {menor}");
        }
    }
}
