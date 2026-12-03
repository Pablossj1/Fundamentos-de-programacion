namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 49: Dado un número, devuelva el inverso del número (Mientras).
/// </summary>
using System;

public class Problema49 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int i = 0;
        while (n > 0) {
            int d = n % 10;
            n = n / 10;
            i = i * 10 + d;
        }
        Console.WriteLine($"\nInverso: {i}");
    }
}
}
