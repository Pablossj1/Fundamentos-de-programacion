/// <summary>
/// Propuesto 26: Una frutería ofrece manzanas con descuento según kilos. Ingresar kilos y precio por kilo, determinar cuánto pagará.
/// </summary>
using System;

namespace FundamentosProgramacion.cap04_selectiva_multiple
{
    public class Propuesto26
    {
        public static void Main(string[] args)
        {
            Console.Write("Kilos de manzanas: ");
            double kilos = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Precio por kilo: ");
            double precio = double.Parse(Console.ReadLine() ?? "0");

            double porcentaje;
            if (kilos <= 2.0)
                porcentaje = 0.0;
            else if (kilos <= 5.0)
                porcentaje = 0.10;
            else if (kilos <= 10.0)
                porcentaje = 0.20;
            else
                porcentaje = 0.30;

            double subtotal = kilos * precio;
            double descuento = subtotal * porcentaje;
            double total = subtotal - descuento;
            Console.WriteLine($"\nSubtotal: {subtotal:F2}");
            Console.WriteLine($"Descuento ({porcentaje * 100:F0}%): {descuento:F2}");
            Console.WriteLine($"Total a pagar: {total:F2}");
        }
    }
}
