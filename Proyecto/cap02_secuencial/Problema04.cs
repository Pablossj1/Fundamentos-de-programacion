namespace FundamentosProgramacion.cap02_secuencial
{
/// <summary>
/// Problema 4: Hallar la potencia de a^n, donde «a» y «n» pertenecen a Z+.
/// </summary>
using System;

public class Problema04 {
    public static void Main(string[] args) {
        Console.Write("a: ");
        int a = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int p = (int) Math.Pow(a, n);
        Console.WriteLine($"\nPotencia: {p}");
    }
}
}
