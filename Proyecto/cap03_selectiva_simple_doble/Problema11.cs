namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 11: Dados dos números enteros diferentes, devolver el número mayor.
/// </summary>
using System;

public class Problema11 {
    public static void Main(string[] args) {
        Console.Write("Numero 1: ");
        int n1 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Numero 2: ");
        int n2 = int.Parse(Console.ReadLine() ?? "0");
        int m = 0;
        if (n1 > n2) {
            m = n1;
        }
        if (n2 > n1) {
            m = n2;
        }
        Console.WriteLine($"\nMayor: {m}");
    }
}
}
