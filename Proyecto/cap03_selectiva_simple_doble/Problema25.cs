namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 25: Dada la hora, minuto y segundo, encuentre la hora del siguiente segundo.
/// </summary>
using System;

public class Problema25 {
    public static void Main(string[] args) {
        Console.Write("Hora: ");
        int h = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Minuto: ");
        int m = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Segundo: ");
        int s = int.Parse(Console.ReadLine() ?? "0");

        s += 1;
        if (s == 60) {
            s = 0;
            m += 1;
            if (m == 60) {
                m = 0;
                h += 1;
                if (h == 24) {
                    h = 0;
                }
            }
        }
        Console.WriteLine($"\nHora: {h}");
        Console.WriteLine($"Minuto: {m}");
        Console.WriteLine($"Segundo: {s}");
    }
}
}
