namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 55: Dado un número entero en base 10, convertir el número a otra base menor que 10 (Mientras).
/// </summary>
using System;

public class Problema55 {
    public static void Main(string[] args) {
        Console.Write("Numero Base 10: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Convertir a base: ");
        int b = int.Parse(Console.ReadLine() ?? "0");
        int i = 0, r = 0;
        while (n > 0) {
            int d = n % b;
            n /= b;
            i = i * 10 + d;
        }
        while (i > 0) {
            int d = i % 10;
            i /= 10;
            r = r * 10 + d;
        }
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
