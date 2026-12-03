namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 21: Al ingresar el valor de una temperatura, obtener el tipo de clima.
/// </summary>
using System;

public class Problema21 {
    public static void Main(string[] args) {
        Console.Write("Temperatura: ");
        int t = int.Parse(Console.ReadLine() ?? "0");
        string c;
        if (t < 10) {
            c = "FRIO";
        } else if (t <= 20) {
            c = "NUBLADO";
        } else if (t <= 30) {
            c = "CALOR";
        } else {
            c = "TROPICAL";
        }
        Console.WriteLine($"\nClima: {c}");
    }
}
}
