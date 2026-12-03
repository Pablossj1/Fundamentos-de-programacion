/// <summary>
/// Propuesto 22: Lea un número del 1 al 7 y devuelva el día de la semana, considere que 1 es Domingo.
/// </summary>
using System;

namespace FundamentosProgramacion.cap04_selectiva_multiple
{
    public class Propuesto22
    {
        public static void Main(string[] args)
        {
            Console.Write("Numero de dia (1-7): ");
            int dia = int.Parse(Console.ReadLine() ?? "0");
            string nombre;
            switch (dia)
            {
                case 1: nombre = "Domingo"; break;
                case 2: nombre = "Lunes"; break;
                case 3: nombre = "Martes"; break;
                case 4: nombre = "Miercoles"; break;
                case 5: nombre = "Jueves"; break;
                case 6: nombre = "Viernes"; break;
                case 7: nombre = "Sabado"; break;
                default: nombre = "Dia invalido"; break;
            }
            Console.WriteLine($"\nDia: {nombre}");
        }
    }
}
