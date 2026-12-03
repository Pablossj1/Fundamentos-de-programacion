namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 53: Dado un número, determine si se trata de un número primo (Mientras).
/// </summary>
using System;

public class Problema53 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        bool flag = true;
        int i = 2;
        while (i <= n / 2) {
            if (n % i == 0) {
                flag = false;
                break;
            }
            i++;
        }
        string r;
        if (flag && n > 1) {
            r = "ES PRIMO";
        } else {
            r = "NO ES PRIMO";
        }
        Console.WriteLine($"\nRespuesta: {r}");
    }
}
}
