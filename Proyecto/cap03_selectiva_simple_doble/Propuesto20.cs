/// <summary>
/// Propuesto 20: Tipo de triángulo según sus lados
/// </summary>
using System;

namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
    public class Propuesto20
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
            if (!esTriangulo)
            {
                Console.WriteLine("Las longitudes NO forman un triángulo.");
            }
            else if (a == b && b == c)
            {
                Console.WriteLine("Triángulo Equilátero");
            }
            else if (a == b || a == c || b == c)
            {
                Console.WriteLine("Triángulo Isósceles");
            }
            else
            {
                Console.WriteLine("Triángulo Escaleno");
            }
        }
    }
}
