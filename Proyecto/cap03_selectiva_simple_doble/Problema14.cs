namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 14: Determinar si un número es múltiplo de 3 y 5.
/// </summary>
using System;

public class Problema14 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        string r;
        if (n % 3 == 0 && n % 5 == 0) {
            r = "SI ES MULTIPLO DE 3 Y 5";
        } else {
            r = "NO ES MULTIPLO DE 3 Y 5";
        }
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
