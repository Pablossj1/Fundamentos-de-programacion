/// <summary>
/// Propuesto 10: Convertir grados sexagesimales a centesimales
/// </summary>
using System;

namespace FundamentosProgramacion.cap02_secuencial
{
    public class Propuesto10
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese los grados sexagesimales: ");
            double s = double.Parse(Console.ReadLine() ?? "0");
            double c = s * 10.0 / 9.0;
            Console.WriteLine($"Grados centesimales: {c:F4}");
        }
    }
}
