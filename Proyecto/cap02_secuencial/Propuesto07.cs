/// <summary>
/// Propuesto 7: Equivalente de horas en minutos y segundos
/// </summary>
using System;

namespace FundamentosProgramacion.cap02_secuencial
{
    public class Propuesto07
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad de horas: ");
            double horas = double.Parse(Console.ReadLine() ?? "0");
            double minutos = horas * 60.0;
            double segundos = horas * 3600.0;
            Console.WriteLine($"Minutos: {minutos:F2}");
            Console.WriteLine($"Segundos: {segundos:F2}");
        }
    }
}
