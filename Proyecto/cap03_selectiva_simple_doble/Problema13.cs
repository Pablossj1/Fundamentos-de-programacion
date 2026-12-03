namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 13: Dado un caracter determinar si es una vocal.
/// </summary>
using System;

public class Problema13 {
    public static void Main(string[] args) {
        Console.Write("Caracter: ");
        string entrada = Console.ReadLine() ?? "";
        char c = entrada.Length > 0 ? entrada[0] : ' ';
        string r = "NO ES VOCAL";
        if (c == 'a' || c == 'A' || c == 'e' || c == 'E' || c == 'i' || c == 'I' || c == 'o' || c == 'O' || c == 'u' || c == 'U') {
            r = "ES VOCAL";
        }
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
