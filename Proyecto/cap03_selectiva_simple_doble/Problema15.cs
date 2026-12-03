namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 15: Determinar si un número entero es par o impar.
/// </summary>
using System;

public class Problema15 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        string r;
        if (n % 2 == 0) {
            r = "PAR";
        } else {
            r = "IMPAR";
        }
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
