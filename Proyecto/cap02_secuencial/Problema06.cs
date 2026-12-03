namespace FundamentosProgramacion.cap02_secuencial
{
/// <summary>
/// Problema 6: Dado un número de 5 dígitos, devolver el número en orden inverso.
/// </summary>
using System;

public class Problema06 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        int r = n % 10;
        n = n / 10;
        int ni = r * 10;

        r = n % 10;
        n = n / 10;
        ni = (ni + r) * 10;

        r = n % 10;
        n = n / 10;
        ni = (ni + r) * 10;

        r = n % 10;
        n = n / 10;
        ni = (ni + r) * 10;

        ni = ni + n;
        Console.WriteLine($"\nInverso: {ni}");
    }
}
}
