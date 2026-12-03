namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 26: Al ingresar un número entre 1 y 4, devolver la estación del año.
/// </summary>
using System;

public class Problema26 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        string e = "";
        switch (n) {
            case 1: e = "VERANO"; break;
            case 2: e = "OTOÑO"; break;
            case 3: e = "INVIERNO"; break;
            case 4: e = "PRIMAVERA"; break;
        }
        Console.WriteLine($"\nEstacion: {e}");
    }
}
}
