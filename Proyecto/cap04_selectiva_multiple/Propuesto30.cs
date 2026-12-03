/// <summary>
/// Propuesto 30: Dada una fecha (día, mes, año), determine cuántos días faltan para que acabe el año (considere año bisiesto).
/// </summary>
using System;

namespace FundamentosProgramacion.cap04_selectiva_multiple
{
    public class Propuesto30
    {
        public static void Main(string[] args)
        {
            Console.Write("Dia: ");
            int dia = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Mes (1-12): ");
            int mes = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Anio: ");
            int anio = int.Parse(Console.ReadLine() ?? "0");

            bool bisiesto = (anio % 4 == 0 && anio % 100 != 0) || (anio % 400 == 0);
            int[] diasMes = { 31, bisiesto ? 29 : 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            if (mes >= 1 && mes <= 12 && dia >= 1 && dia <= diasMes[mes - 1])
            {
                int transcurridos = dia;
                for (int i = 0; i < mes - 1; i++)
                {
                    transcurridos += diasMes[i];
                }
                int totalAnio = bisiesto ? 366 : 365;
                int faltan = totalAnio - transcurridos;
                Console.WriteLine($"\nDias que faltan para acabar el anio: {faltan}");
            }
            else
            {
                Console.WriteLine("\nFecha invalida");
            }
        }
    }
}
