/// <summary>
/// Propuesto 24: Dado el número de un canal de televisión, determine cuál es el nombre del canal.
/// </summary>
using System;

namespace FundamentosProgramacion.cap04_selectiva_multiple
{
    public class Propuesto24
    {
        public static void Main(string[] args)
        {
            Console.Write("Numero de canal (2, 4, 5, 7, 9, 13): ");
            int canal = int.Parse(Console.ReadLine() ?? "0");
            string nombre;
            switch (canal)
            {
                case 2: nombre = "Latina"; break;
                case 4: nombre = "America TV"; break;
                case 5: nombre = "Panamericana"; break;
                case 7: nombre = "TV Peru"; break;
                case 9: nombre = "ATV"; break;
                case 13: nombre = "Global TV"; break;
                default: nombre = "Canal desconocido"; break;
            }
            Console.WriteLine($"\nCanal: {nombre}");
        }
    }
}
