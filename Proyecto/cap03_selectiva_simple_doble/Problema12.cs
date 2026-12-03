namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 12: Determinar si un número entero es positivo, negativo o neutro.
/// </summary>
using System;

public class Problema12 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        string r;
        if (n > 0) {
            r = "POSITIVO";
        } else if (n < 0) {
            r = "NEGATIVO";
        } else {
            r = "NEUTRO";
        }
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
