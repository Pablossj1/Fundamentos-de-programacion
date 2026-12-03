/// <summary>
/// Propuesto 5: Porcentaje de cuatro números enteros respecto a su suma
/// </summary>
using System;

namespace FundamentosProgramacion.cap02_secuencial
{
    public class Propuesto05
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese el primer número entero: ");
            int n1 = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el segundo número entero: ");
            int n2 = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el tercer número entero: ");
            int n3 = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el cuarto número entero: ");
            int n4 = int.Parse(Console.ReadLine() ?? "0");
            int suma = n1 + n2 + n3 + n4;
            if (suma == 0)
            {
                Console.WriteLine("Error: La suma de los 4 números es 0, no se puede calcular el porcentaje.");
                return;
            }
            double p1 = (n1 * 100.0) / suma;
            double p2 = (n2 * 100.0) / suma;
            double p3 = (n3 * 100.0) / suma;
            double p4 = (n4 * 100.0) / suma;
            Console.WriteLine($"Suma total: {suma}");
            Console.WriteLine($"Porcentaje 1: {p1:F2}%");
            Console.WriteLine($"Porcentaje 2: {p2:F2}%");
            Console.WriteLine($"Porcentaje 3: {p3:F2}%");
            Console.WriteLine($"Porcentaje 4: {p4:F2}%");
        }
    }
}
