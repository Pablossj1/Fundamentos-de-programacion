namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 24: Elabore un algoritmo que obtenga las raíces reales de una ecuación de segundo grado.
/// </summary>
using System;

public class Problema24 {
    public static void Main(string[] args) {
        Console.Write("a: ");
        double a = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("b: ");
        double b = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("c: ");
        double c = double.Parse(Console.ReadLine() ?? "0");

        double d = Math.Pow(b, 2.0) - 4.0 * a * c;
        double x1, x2;
        if (a != 0 && d >= 0) {
            x1 = (-b + Math.Sqrt(d)) / (2 * a);
            x2 = (-b - Math.Sqrt(d)) / (2 * a);
        } else {
            x1 = 0;
            x2 = 0;
        }
        Console.WriteLine($"\nx1: {x1}");
        Console.WriteLine($"x2: {x2}");
    }
}
}
