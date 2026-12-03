namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 19: Un restaurante ofrece descuento del 10% hasta S/.100.00 y 20% para consumos mayores. Impuesto 19%.
/// </summary>
using System;

public class Problema19 {
    public static void Main(string[] args) {
        const float D1 = 0.1F;
        const float D2 = 0.2F;
        const float IGV = 0.19F;
        Console.Write("Consumo: ");
        float c = float.Parse(Console.ReadLine() ?? "0");
        float m_d, m_igv, p;
        if (c <= 100) {
            m_d = c * D1;
        } else {
            m_d = c * D2;
        }
        m_igv = (c - m_d) * IGV;
        p = c - m_d + m_igv;
        Console.WriteLine($"\nMonto descuento: {m_d}");
        Console.WriteLine($"Impuesto IGV: {m_igv}");
        Console.WriteLine($"Importe a pagar: {p}");
    }
}
}
