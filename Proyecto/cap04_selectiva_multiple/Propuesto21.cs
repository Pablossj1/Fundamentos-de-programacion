/// <summary>
/// Propuesto 21: Dado el número de un mes (1-12), devolver el mes en letras.
/// </summary>
using System;

namespace FundamentosProgramacion.cap04_selectiva_multiple
{
    public class Propuesto21
    {
        public static void Main(string[] args)
        {
            Console.Write("Numero de mes (1-12): ");
            int mes = int.Parse(Console.ReadLine() ?? "0");
            string nombre;
            switch (mes)
            {
                case 1: nombre = "Enero"; break;
                case 2: nombre = "Febrero"; break;
                case 3: nombre = "Marzo"; break;
                case 4: nombre = "Abril"; break;
                case 5: nombre = "Mayo"; break;
                case 6: nombre = "Junio"; break;
                case 7: nombre = "Julio"; break;
                case 8: nombre = "Agosto"; break;
                case 9: nombre = "Septiembre"; break;
                case 10: nombre = "Octubre"; break;
                case 11: nombre = "Noviembre"; break;
                case 12: nombre = "Diciembre"; break;
                default: nombre = "Mes invalido"; break;
            }
            Console.WriteLine($"\nMes: {nombre}");
        }
    }
}
