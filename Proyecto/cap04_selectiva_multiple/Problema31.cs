namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 31: Dada la nota promedio de un alumno, obtener la categoría.
/// </summary>
using System;

public class Problema31 {
    public static void Main(string[] args) {
        Console.Write("Promedio: ");
        int p = int.Parse(Console.ReadLine() ?? "0");
        string c = "";
        if (p >= 0 && p <= 5) {
            c = "PESIMO";
        } else if (p >= 6 && p <= 10) {
            c = "MALO";
        } else if (p >= 11 && p <= 14) {
            c = "REGULAR";
        } else if (p >= 15 && p <= 17) {
            c = "BUENO";
        } else if (p >= 18 && p <= 20) {
            c = "EXCELENTE";
        }
        Console.WriteLine($"\nCategoria: {c}");
    }
}
}
