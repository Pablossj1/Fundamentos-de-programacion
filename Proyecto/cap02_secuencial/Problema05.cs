namespace FundamentosProgramacion.cap02_secuencial
{
/// <summary>
/// Problema 5: Hallar la radicación de la raíz n-ésima de a, donde a y n pertenecen a Z+.
/// </summary>
using System;

public class Problema05 {
    public static void Main(string[] args) {
        Console.Write("a: ");
        double a = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("n: ");
        double n = double.Parse(Console.ReadLine() ?? "1");
        double r = Math.Pow(a, 1.0 / n);
        Console.WriteLine($"\nRadicacion: {r}");
    }
}
}
