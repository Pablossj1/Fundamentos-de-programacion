namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 22: Descuento o recargo según tipo de cliente (G/A) y forma de pago (C/P).
/// </summary>
using System;

public class Problema22 {
    public static void Main(string[] args) {
        const float DESC_G = 0.15F;
        const float DESC_A = 0.2F;
        const float REC_G = 0.1F;
        const float REC_A = 0.05F;

        Console.Write("Monto de compra: ");
        float mc = float.Parse(Console.ReadLine() ?? "0");
        Console.Write("Tipo de cliente: ");
        char tc = char.ToUpper((Console.ReadLine() ?? "G")[0]);
        Console.Write("Forma de pago: ");
        char fp = char.ToUpper((Console.ReadLine() ?? "C")[0]);

        float m, tp;
        string r;
        if (tc == 'G') {
            if (fp == 'C') {
                m = mc * DESC_G;
                tp = mc - m;
                r = "DESCUENTO 15%";
            } else {
                m = mc * REC_G;
                tp = mc + m;
                r = "RECARGO 10%";
            }
        } else {
            if (fp == 'C') {
                m = mc * DESC_A;
                tp = mc - m;
                r = "DESCUENTO 20%";
            } else {
                m = mc * REC_A;
                tp = mc + m;
                r = "RECARGO 5%";
            }
        }
        Console.WriteLine($"\n{r}: {m}");
        Console.WriteLine($"Total a pagar: {tp}");
    }
}
}
