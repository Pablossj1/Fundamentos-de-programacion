namespace FundamentosProgramacion.cap02_secuencial
{
/// <summary>
/// Problema 3: Dado el valor de venta de un producto, hallar el IGV (19 %) y el precio de venta.
/// </summary>
using System;

public class Problema03 {
    public static void Main(string[] args) {
        Console.Write("Valor de venta: ");
        double vv = double.Parse(Console.ReadLine() ?? "0");
        double igv = vv * 0.19;
        double pv = vv + igv;
        Console.WriteLine($"\nIGV: {igv}");
        Console.WriteLine($"precio de venta: {pv}");
    }
}
}
