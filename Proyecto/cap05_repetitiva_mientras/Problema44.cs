namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 44: Obtener la cantidad de los primeros N números múltiplos de 5 (Mientras).
/// </summary>
using System;

public class Problema44 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int c = 0, i = 1;
        while (i <= n) {
            if (i % 5 == 0) {
                c += 1;
            }
            i++;
        }
        Console.WriteLine($"\nCantidad: {c}");
    }
}
}
