/// <summary>
/// Propuesto 19: Determinar si tres longitudes forman un triángulo
/// </summary>
using System;

namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
    public class Propuesto19
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese la longitud del lado a: ");
            double a = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese la longitud del lado b: ");
            double b = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese la longitud del lado c: ");
            double c = double.Parse(Console.ReadLine() ?? "0");
            bool esTriangulo = a > 0 && b > 0 && c > 0
                && a > Math.Abs(b - c) && a < b + c
                && b > Math.Abs(a - c) && b < a + c
                && c > Math.Abs(a - b) && c < a + b;
            if (esTriangulo)
            {
                Console.WriteLine("Las longitudes forman un triángulo.");
            }
            else
            {
                Console.WriteLine("Las longitudes NO forman un triángulo.");
            }
        }
    }
}
