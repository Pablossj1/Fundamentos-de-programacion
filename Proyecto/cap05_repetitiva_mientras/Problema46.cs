namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 46: Dado un número, determinar la cantidad de dígitos pares que contiene (Mientras).
/// </summary>
using System;

public class Problema46 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int c = 0;
        while (n > 0) {
            int d = n % 10;
            if (d % 2 == 0) {
                c += 1;
            }
            n /= 10;
        }
        Console.WriteLine($"\nCant. Digito pares: {c}");
    }
}
}
