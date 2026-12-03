/// <summary>
/// Propuesto 33: Calcular la suma y el producto de los N primeros números naturales múltiplos de 3 (3, 6, 9, ..., 3*N).
/// </summary>
using System;

namespace FundamentosProgramacion.cap05_repetitiva_mientras
{
    public class Propuesto33
    {
        public static void Main(string[] args)
        {
            Console.Write("Cantidad N de multiplos de 3: ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            long suma = 0;
            long producto = (n > 0) ? 1 : 0;
            int i = 1;
            while (i <= n)
            {
                long mult = 3L * i;
                suma += mult;
                producto *= mult;
                i++;
            }
            Console.WriteLine($"\nSuma: {suma}");
            Console.WriteLine($"Producto: {producto}");
        }
    }
}
