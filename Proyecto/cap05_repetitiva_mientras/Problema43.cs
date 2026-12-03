namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 43: Dado un rango de números enteros, obtener la cantidad de números pares que contiene (Mientras).
/// </summary>
using System;

public class Problema43 {
    public static void Main(string[] args) {
        Console.Write("Num. Inicial: ");
        int ni = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Num. Final: ");
        int nf = int.Parse(Console.ReadLine() ?? "0");
        int cp = 0;
        int i = ni + 1;
        while (i < nf) {
            if (i % 2 == 0) {
                cp += 1;
            }
            i++;
        }
        Console.WriteLine($"\nCant. Pares: {cp}");
    }
}
}
