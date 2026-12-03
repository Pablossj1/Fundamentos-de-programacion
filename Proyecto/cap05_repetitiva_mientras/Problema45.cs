namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 45: Dado un número, determinar cuántos dígitos tiene (Mientras).
/// </summary>
using System;

public class Problema45 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int c = 0;
        while (n > 0) {
            n = n / 10;
            c += 1;
        }
        Console.WriteLine($"\nCant. Digitos: {c}");
    }
}
}
