namespace FundamentosProgramacion.cap02_secuencial
{
/// <summary>
/// Problema 7: Determinar la suma de los N primeros números enteros positivos.
/// </summary>
using System;

public class Problema07 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int s = (n * (n + 1)) / 2;
        Console.WriteLine($"\nSuma: {s}");
    }
}
}
