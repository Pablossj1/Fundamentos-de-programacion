/// <summary>
/// Propuesto 11: Determinar si una persona es mayor o menor de edad
/// </summary>
using System;

namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
    public class Propuesto11
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese la edad de la persona: ");
            int edad = int.Parse(Console.ReadLine() ?? "0");
            if (edad >= 18)
            {
                Console.WriteLine("Es mayor de edad.");
            }
            else
            {
                Console.WriteLine("Es menor de edad.");
            }
        }
    }
}
