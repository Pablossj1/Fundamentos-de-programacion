namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 42: Dado un rango de números enteros, obtener la cantidad de números enteros que contiene (Mientras).
/// </summary>
using System;

public class Problema42 {
    public static void Main(string[] args) {
        Console.Write("Num. Inicial: ");
        int ni = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Num. Final: ");
        int nf = int.Parse(Console.ReadLine() ?? "0");
        int c = 0;
        int i = ni + 1;
        while (i < nf) {
            c += 1;
            i++;
        }
        Console.WriteLine($"\nCantidad: {c}");
    }
}
}
