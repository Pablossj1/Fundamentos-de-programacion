namespace FundamentosProgramacion.cap02_secuencial
{
/// <summary>
/// Problema 8: Calcular el interés compuesto generado por un capital depositado.
/// </summary>
using System;

public class Problema08 {
    public static void Main(string[] args) {
        Console.Write("Capital: ");
        double c = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Tasa de interes: ");
        double r = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Tiempo: ");
        double t = double.Parse(Console.ReadLine() ?? "0");
        double m = Math.Pow(1.0 + r / 100.0, t) * c;
        double i = m - c;
        Console.WriteLine($"\nInteres: {i}");
        Console.WriteLine($"Monto: {m}");
    }
}
}
