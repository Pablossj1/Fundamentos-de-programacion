namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 37: Calificar lanzamiento de tres dados según cantidad de seis obtenidos.
/// </summary>
using System;

public class Problema37 {
    public static void Main(string[] args) {
        Console.Write("Dado 1: ");
        int d1 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Dado 2: ");
        int d2 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Dado 3: ");
        int d3 = int.Parse(Console.ReadLine() ?? "0");
        string p;
        if (d1 == 6 && d2 == 6 && d3 == 6) {
            p = "ORO";
        } else if ((d1 == 6 && d2 == 6) || (d1 == 6 && d3 == 6) || (d2 == 6 && d3 == 6)) {
            p = "PLATA";
        } else if (d1 == 6 || d2 == 6 || d3 == 6) {
            p = "BRONCE";
        } else {
            p = "PERDIO";
        }
        Console.WriteLine($"\nPremio: {p}");
    }
}
}
