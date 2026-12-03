namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 34: Importe de examen de admisión según colegio (N/P) y nivel (A/B/C).
/// </summary>
using System;

public class Problema34 {
    public static void Main(string[] args) {
        Console.Write("Colegio: ");
        char c = char.ToUpper((Console.ReadLine() ?? "N")[0]);
        Console.Write("Nivel: ");
        char n = char.ToUpper((Console.ReadLine() ?? "A")[0]);
        int mp = 0;
        if (c == 'N') {
            if (n == 'A') mp = 300;
            else if (n == 'B') mp = 200;
            else if (n == 'C') mp = 100;
        } else if (c == 'P') {
            if (n == 'A') mp = 400;
            else if (n == 'B') mp = 300;
            else if (n == 'C') mp = 200;
        }
        Console.WriteLine($"\nMonto a pagar: {mp}");
    }
}
}
