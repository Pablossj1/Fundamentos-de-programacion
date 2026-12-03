namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
/// <summary>
/// Problema 54: Dado un número y su base, determine si el número pertenece a la base ingresada (Mientras).
/// </summary>
using System;

public class Problema54 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Base: ");
        int b = int.Parse(Console.ReadLine() ?? "0");
        bool flag = true;
        int temp = n;
        while (temp > 0) {
            int d = temp % 10;
            temp /= 10;
            if (d >= b) {
                flag = false;
                break;
            }
        }
        string r;
        if (flag) {
            r = "BASE CORRECTA";
        } else {
            r = "BASE INCORRECTA";
        }
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
