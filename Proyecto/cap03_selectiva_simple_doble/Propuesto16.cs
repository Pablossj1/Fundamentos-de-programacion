/// <summary>
/// Propuesto 16: Promedio de las tres mejores notas de cuatro y condición de aprobación
/// </summary>
using System;

namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
    public class Propuesto16
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese la nota 1: ");
            double n1 = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese la nota 2: ");
            double n2 = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese la nota 3: ");
            double n3 = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese la nota 4: ");
            double n4 = double.Parse(Console.ReadLine() ?? "0");
            double menor = n1;
            if (n2 < menor) menor = n2;
            if (n3 < menor) menor = n3;
            if (n4 < menor) menor = n4;
            double promedio = (n1 + n2 + n3 + n4 - menor) / 3.0;
            Console.WriteLine($"Promedio de las 3 mejores notas: {promedio:F2}");
            if (promedio >= 11.0)
            {
                Console.WriteLine("Aprobado");
            }
            else
            {
                Console.WriteLine("Desaprobado");
            }
        }
    }
}
