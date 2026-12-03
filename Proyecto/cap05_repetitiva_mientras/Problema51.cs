namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 51: Obtenga el cociente y el residuo de una división mediante restas sucesivas (Mientras).
/// </summary>
using System;

public class Problema51 {
    public static void Main(string[] args) {
        Console.Write("Numerador: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Denominador: ");
        int d = int.Parse(Console.ReadLine() ?? "1");
        int c = 0;
        while (n >= d) {
            n -= d;
            c++;
        }
        int r = n;
        Console.WriteLine($"\nCociente: {c}");
        Console.WriteLine($"Residuo: {r}");
    }
}
}
