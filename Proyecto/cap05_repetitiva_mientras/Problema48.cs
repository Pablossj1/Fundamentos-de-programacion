namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 48: Dados 2 números, diga si son amigos (Mientras).
/// </summary>
using System;

public class Problema48 {
    public static void Main(string[] args) {
        Console.Write("Numero 1: ");
        int n1 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Numero 2: ");
        int n2 = int.Parse(Console.ReadLine() ?? "0");

        int s1 = 0, s2 = 0;
        int i = 1;
        while (i <= n1 / 2) {
            if (n1 % i == 0) {
                s1 += i;
            }
            i++;
        }

        i = 1;
        while (i <= n2 / 2) {
            if (n2 % i == 0) {
                s2 += i;
            }
            i++;
        }

        string r;
        if (n1 == s2 && n2 == s1) {
            r = "SON AMIGOS";
        } else {
            r = "NO SON AMIGOS";
        }
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
