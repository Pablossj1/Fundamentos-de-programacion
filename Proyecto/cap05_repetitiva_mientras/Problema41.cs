namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 41: Obtener la suma de los primeros N números naturales positivos (Mientras).
/// </summary>
using System;

public class Problema41 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int i = 1, s = 0;
        while (i <= n) {
            s += i;
            i += 1;
        }
        Console.WriteLine($"\nSuma: {s}");
    }
}
}
