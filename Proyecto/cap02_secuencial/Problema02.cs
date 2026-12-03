namespace FundamentosProgramacion.cap02_secuencial
{
/// <summary>
/// Problema 2: Hallar el cociente y el residuo (resto) de dos números enteros.
/// </summary>
using System;

public class Problema02 {
    public static void Main(string[] args) {
        Console.Write("Numero 1: ");
        int n1 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Numero 2: ");
        int n2 = int.Parse(Console.ReadLine() ?? "0");
        int c = n1 / n2;
        int r = n1 % n2;
        Console.WriteLine($"\nCociente: {c}");
        Console.WriteLine($"Residuo: {r}");
    }
}
}
