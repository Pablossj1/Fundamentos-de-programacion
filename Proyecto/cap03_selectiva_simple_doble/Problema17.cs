namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 17: Dado un número, devolver el doble si el número no es par; caso contrario, el triple.
/// </summary>
using System;

public class Problema17 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int r;
        if (!(n % 2 == 0)) {
            r = n * 2;
        } else {
            r = n * 3;
        }
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
