namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 47: Dado un número, devolver el dígito mayor (Mientras).
/// </summary>
using System;

public class Problema47 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int m = 0;
        while (n > 0) {
            int d = n % 10;
            if (d > m) {
                m = d;
            }
            n /= 10;
        }
        Console.WriteLine($"\nDigito mayor: {m}");
    }
}
}
