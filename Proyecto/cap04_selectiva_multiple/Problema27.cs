namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 27: Dado un número entero de un dígito (de 0 al 9), devolver el número en letras.
/// </summary>
using System;

public class Problema27 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        string l = "";
        switch (n) {
            case 0: l = "CERO"; break;
            case 1: l = "UNO"; break;
            case 2: l = "DOS"; break;
            case 3: l = "TRES"; break;
            case 4: l = "CUATRO"; break;
            case 5: l = "CINCO"; break;
            case 6: l = "SEIS"; break;
            case 7: l = "SIETE"; break;
            case 8: l = "OCHO"; break;
            case 9: l = "NUEVE"; break;
        }
        Console.WriteLine($"\nLetra: {l}");
    }
}
}
