namespace FundamentosProgramacion.cap02_secuencial
{
/// <summary>
/// Problema 9: Crear un programa para encontrar el área de un círculo.
/// </summary>
using System;

public class Problema09 {
    public static void Main(string[] args) {
        const double PI = 3.14159;
        Console.Write("Radio: ");
        double r = double.Parse(Console.ReadLine() ?? "0");
        double a = PI * Math.Pow(r, 2);
        Console.WriteLine($"\nArea: {a}");
    }
}
}
