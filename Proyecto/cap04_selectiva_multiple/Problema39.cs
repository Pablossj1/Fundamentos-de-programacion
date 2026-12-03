namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 39: Dada una fecha válida, halle la fecha del siguiente día.
/// </summary>
using System;

public class Problema39 {
    public static void Main(string[] args) {
        Console.Write("Dia: ");
        int d = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Mes: ");
        int m = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Año: ");
        int a = int.Parse(Console.ReadLine() ?? "0");

        int dmax = 0;
        switch (m) {
            case 1:
            case 3:
            case 5:
            case 7:
            case 8:
            case 10:
            case 12:
                dmax = 31;
                break;
            case 4:
            case 6:
            case 9:
            case 11:
                dmax = 30;
                break;
            case 2:
                if (a % 4 == 0 && (a % 100 != 0 || a % 400 == 0))
                    dmax = 29;
                else
                    dmax = 28;
                break;
        }

        d = d + 1;
        if (d > dmax) {
            d = 1;
            m += 1;
            if (m == 13) {
                m = 1;
                a++;
            }
        }

        Console.WriteLine($"\nDia: {d}");
        Console.WriteLine($"Mes: {m}");
        Console.WriteLine($"Año: {a}");
    }
}
}
