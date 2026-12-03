namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 28: Dados dos números enteros y un operador (+, -, * y /), devolver la operación de los dos números.
/// </summary>
using System;

public class Problema28 {
    public static void Main(string[] args) {
        Console.Write("Operacion: ");
        char op = (Console.ReadLine() ?? "+")[0];
        Console.Write("Numero 1: ");
        int n1 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Numero 2: ");
        int n2 = int.Parse(Console.ReadLine() ?? "0");
        int r = 0;
        if (op == '+') {
            r = n1 + n2;
        } else if (op == '-') {
            r = n1 - n2;
        } else if (op == '*') {
            r = n1 * n2;
        } else if (op == '/') {
            if (n2 != 0) {
                r = n1 / n2;
            } else {
                r = 0;
            }
        }
        Console.WriteLine($"\nResultado: {r}");
    }
}
}
