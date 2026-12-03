namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 18: Dados 3 números, devolver los números en orden ascendente.
/// </summary>
using System;

public class Problema18 {
    public static void Main(string[] args) {
        Console.Write("Numero 1: ");
        int n1 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Numero 2: ");
        int n2 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Numero 3: ");
        int n3 = int.Parse(Console.ReadLine() ?? "0");
        int mayor, menor, inter;
        if (n1 > n2 && n1 > n3) {
            mayor = n1;
        } else {
            if (n2 > n1 && n2 > n3) {
                mayor = n2;
            } else {
                mayor = n3;
            }
        }
        if (n1 < n2 && n1 < n3) {
            menor = n1;
        } else {
            if (n2 < n1 && n2 < n3) {
                menor = n2;
            } else {
                menor = n3;
            }
        }
        inter = (n1 + n2 + n3) - (mayor + menor);
        Console.WriteLine($"\nMayor: {mayor}");
        Console.WriteLine($"Intermedio: {inter}");
        Console.WriteLine($"Menor : {menor}");
    }
}
}
