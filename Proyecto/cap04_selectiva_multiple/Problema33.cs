namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 33: Determinar facultad según puntaje de ingreso.
/// </summary>
using System;

public class Problema33 {
    public static void Main(string[] args) {
        Console.Write("Puntaje: ");
        int p = int.Parse(Console.ReadLine() ?? "0");
        string f = "";
        if (p >= 70 && p <= 79)
            f = "CIENCIAS";
        else if (p >= 80 && p <= 89)
            f = "INDUSTRIAL";
        else if (p >= 90 && p <= 99)
            f = "ELECTRONICA";
        else if (p >= 100)
            f = "SISTEMAS";
        else
            f = "NINGUNA";
        Console.WriteLine($"\nFacultad: {f}");
    }
}
}
