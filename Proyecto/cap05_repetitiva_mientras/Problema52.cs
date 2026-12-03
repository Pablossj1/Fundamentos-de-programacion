namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 52: Determine si un número es capicúa o no (Mientras).
/// </summary>
using System;

public class Problema52 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int t = n, i = 0;
        while (t > 0) {
            int d = t % 10;
            t /= 10;
            i = i * 10 + d;
        }
        string r;
        if (n == i) {
            r = "ES CAPICUA";
        } else {
            r = "NO ES CAPICUA";
        }
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
