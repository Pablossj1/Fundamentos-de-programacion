namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 30: Al ingresar el número de un mes, devolver la estación del año.
/// </summary>
using System;

public class Problema30 {
    public static void Main(string[] args) {
        Console.Write("Mes: ");
        int m = int.Parse(Console.ReadLine() ?? "0");
        string e = "";
        switch (m) {
            case 1:
            case 2:
            case 3:
                e = "VERANO";
                break;
            case 4:
            case 5:
            case 6:
                e = "OTOÑO";
                break;
            case 7:
            case 8:
            case 9:
                e = "INVIERNO";
                break;
            case 10:
            case 11:
            case 12:
                e = "PRIMAVERA";
                break;
        }
        Console.WriteLine($"\nEstacion: {e}");
    }
}
}
