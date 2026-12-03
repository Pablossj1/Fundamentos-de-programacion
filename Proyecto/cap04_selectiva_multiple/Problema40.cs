namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 40: Convierta a números romanos, números menores a 4000.
/// </summary>
using System;

public class Problema40 {
    public static void Main(string[] args) {
        Console.Write("Numero: ");
        int n = int.Parse(Console.ReadLine() ?? "0");
        string r = "";
        if (n <= 3999) {
            int u = n % 10;
            n = n / 10;
            int d = n % 10;
            n = n / 10;
            int c = n % 10;
            n = n / 10;
            int m = n % 10;

            switch (m) {
                case 1: r += "M"; break;
                case 2: r += "MM"; break;
                case 3: r += "MMM"; break;
            }
            switch (c) {
                case 1: r += "C"; break;
                case 2: r += "CC"; break;
                case 3: r += "CCC"; break;
                case 4: r += "CD"; break;
                case 5: r += "D"; break;
                case 6: r += "DC"; break;
                case 7: r += "DCC"; break;
                case 8: r += "DCCC"; break;
                case 9: r += "CM"; break;
            }
            switch (d) {
                case 1: r += "X"; break;
                case 2: r += "XX"; break;
                case 3: r += "XXX"; break;
                case 4: r += "XL"; break;
                case 5: r += "L"; break;
                case 6: r += "LX"; break;
                case 7: r += "LXX"; break;
                case 8: r += "LXXX"; break;
                case 9: r += "XC"; break;
            }
            switch (u) {
                case 1: r += "I"; break;
                case 2: r += "II"; break;
                case 3: r += "III"; break;
                case 4: r += "IV"; break;
                case 5: r += "V"; break;
                case 6: r += "VI"; break;
                case 7: r += "VII"; break;
                case 8: r += "VIII"; break;
                case 9: r += "IX"; break;
            }
        }
        Console.WriteLine($"\nRomano: {r}");
    }
}
}
