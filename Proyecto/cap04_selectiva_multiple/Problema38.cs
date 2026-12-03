namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 38: Dado día, mes y año, determine si es una fecha correcta (considerar bisiestos).
/// </summary>
using System;

public class Problema38 {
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

        string r;
        if ((d > 0 && d <= dmax) && (m > 0 && m < 13) && a > 0)
            r = "CORRECTO";
        else
            r = "INCORRECTO";

        Console.WriteLine($"\nRespuesta: {r}");
    }
}
}
