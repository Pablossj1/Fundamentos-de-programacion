namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 29: Dada una letra, determinar si es una vocal.
/// </summary>
using System;

public class Problema29 {
    public static void Main(string[] args) {
        Console.Write("Letra: ");
        string entrada = Console.ReadLine() ?? "";
        char l = entrada.Length > 0 ? entrada[0] : ' ';
        string r;
        if (l == 'a' || l == 'A')
            r = "ES VOCAL";
        else if (l == 'e' || l == 'E')
            r = "ES VOCAL";
        else if (l == 'i' || l == 'I')
            r = "ES VOCAL";
        else if (l == 'o' || l == 'O')
            r = "ES VOCAL";
        else if (l == 'u' || l == 'U')
            r = "ES VOCAL";
        else
            r = "NO ES VOCAL";
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
