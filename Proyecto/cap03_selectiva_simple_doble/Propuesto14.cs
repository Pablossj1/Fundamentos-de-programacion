/// <summary>
/// Propuesto 14: Doble si es positivo, triple si es negativo y cero si es neutro
/// </summary>
using System;

namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
    public class Propuesto14
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese un número entero: ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            int resultado;
            if (n > 0)
            {
                resultado = n * 2;
            }
            else if (n < 0)
            {
                resultado = n * 3;
            }
            else
            {
                resultado = 0;
            }
            Console.WriteLine($"Resultado: {resultado}");
        }
    }
}
