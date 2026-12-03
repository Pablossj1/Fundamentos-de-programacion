namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 23: Elabore un algoritmo que resuelva una ecuación de primer grado: ax + b = 0.
/// </summary>
using System;

public class Problema23 {
    public static void Main(string[] args) {
        Console.Write("a: ");
        float a = float.Parse(Console.ReadLine() ?? "0");
        Console.Write("b: ");
        float b = float.Parse(Console.ReadLine() ?? "0");
        float x;
        if (a != 0) {
            x = -b / a;
        } else {
            x = 0;
        }
        Console.WriteLine($"\nx: {x}");
    }
}
}
