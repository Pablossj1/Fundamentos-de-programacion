/// <summary>
/// Propuesto 29: Obtener ciudad que visitará según sexo y puntaje.
/// </summary>
using System;

namespace FundamentosProgramacion.cap04_selectiva_multiple
{
    public class Propuesto29
    {
        public static void Main(string[] args)
        {
            Console.Write("Sexo (M=Masculino, F=Femenino): ");
            string sexo = (Console.ReadLine() ?? "").Trim().ToUpper();
            Console.Write("Puntaje: ");
            int puntaje = int.Parse(Console.ReadLine() ?? "0");

            string ciudad = "No aplica";
            switch (sexo)
            {
                case "M":
                    if (puntaje >= 18 && puntaje <= 35) ciudad = "Arequipa";
                    else if (puntaje >= 36 && puntaje <= 75) ciudad = "Cuzco";
                    else if (puntaje > 75) ciudad = "Iquitos";
                    break;
                case "F":
                    if (puntaje >= 18 && puntaje <= 35) ciudad = "Cuzco";
                    else if (puntaje >= 36 && puntaje <= 75) ciudad = "Iquitos";
                    else if (puntaje > 75) ciudad = "Arequipa";
                    break;
            }
            Console.WriteLine($"\nCiudad a visitar: {ciudad}");
        }
    }
}
