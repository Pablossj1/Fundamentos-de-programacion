/// <summary>
/// Propuesto 3: Descomponer milímetros en metros, decímetros, centímetros y milímetros
/// </summary>
using System;

namespace FundamentosProgramacion.cap02_secuencial
{
    public class Propuesto03
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad de milímetros: ");
            int totalMm = int.Parse(Console.ReadLine() ?? "0");
            int metros = totalMm / 1000;
            int resto = totalMm % 1000;
            int decimetros = resto / 100;
            resto %= 100;
            int centimetros = resto / 10;
            int milimetros = resto % 10;
            Console.WriteLine($"Metros: {metros}");
            Console.WriteLine($"Decímetros: {decimetros}");
            Console.WriteLine($"Centímetros: {centimetros}");
            Console.WriteLine($"Milímetros: {milimetros}");
        }
    }
}
