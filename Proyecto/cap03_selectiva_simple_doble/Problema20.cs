namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
/// <summary>
/// Problema 20: Escala de consumo en restaurante: hasta 100 (10%), mayor a 100 (20%), mayor a 200 (30%).
/// </summary>
using System;

public class Problema20 {
    public static void Main(string[] args) {
        const float D1 = 0.1F;
        const float D2 = 0.2F;
        const float D3 = 0.3F;
        const float IGV = 0.19F;
        Console.Write("Consumo: ");
        float c = float.Parse(Console.ReadLine() ?? "0");
        float m_d, m_igv, p;
        if (c > 200) {
            m_d = c * D3;
        } else if (c > 100) {
            m_d = c * D2;
        } else {
            m_d = c * D1;
        }
        m_igv = (c - m_d) * IGV;
        p = c - m_d + m_igv;
        Console.WriteLine($"\nMonto descuento: {m_d}");
        Console.WriteLine($"Impuesto IGV: {m_igv}");
        Console.WriteLine($"Importe a pagar: {p}");
    }
}
}
