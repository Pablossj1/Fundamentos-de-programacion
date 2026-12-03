namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 16: Dados tres números enteros, devolver el número mayor.
/// </summary>
using System;

public class Problema16 {
    public static void Main(string[] args) {
        Console.Write("Numero 1: ");
        int n1 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Numero 2: ");
        int n2 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Numero 3: ");
        int n3 = int.Parse(Console.ReadLine() ?? "0");
        int m;
        if (n1 > n2) {
            if (n1 > n3) {
                m = n1;
            } else {
                m = n3;
            }
        } else {
            if (n2 > n3) {
                m = n2;
            } else {
                m = n3;
            }
        }
        Console.WriteLine($"\nMayor: {m}");
    }
}
}
