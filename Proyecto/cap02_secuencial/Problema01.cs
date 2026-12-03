namespace FundamentosProgramacion.cap02_secuencial
{
/// <summary>
/// Problema 1: Dados dos números enteros, hallar la suma.
/// </summary>
using System;

public class Problema01 {
    public static void Main(string[] args) {
        Console.Write("Numero 1: ");
        int n1 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Numero 2: ");
        int n2 = int.Parse(Console.ReadLine() ?? "0");
        int s = n1 + n2;
        Console.WriteLine($"\nSuma: {s}");
    }
}
}
