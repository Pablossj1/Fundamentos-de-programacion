namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 50: Indicar si un número es cubo perfecto (Armstrong) o no (Mientras).
/// </summary>
using System;

public class Problema50 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int t = n, s = 0;
        while (t > 0) {
            int d = t % 10;
            t /= 10;
            s += (int) Math.Pow(d, 3.0);
        }
        string r;
        if (n == s) {
            r = "CUBO PERFECTO";
        } else {
            r = "NO ES CUBO PERFECTO";
        }
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
