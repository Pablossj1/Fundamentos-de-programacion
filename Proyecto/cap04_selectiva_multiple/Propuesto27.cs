/// <summary>
/// Propuesto 27: Obtenga el nombre del estado civil según código: 0=Soltero, 1=Casado, 2=Divorciado, 3=Viudo.
/// </summary>
using System;

namespace FundamentosProgramacion.cap04_selectiva_multiple
{
    public class Propuesto27
    {
        public static void Main(string[] args)
        {
            Console.Write("Codigo de estado civil (0-3): ");
            int codigo = int.Parse(Console.ReadLine() ?? "0");
            string estado;
            switch (codigo)
            {
                case 0: estado = "Soltero"; break;
                case 1: estado = "Casado"; break;
                case 2: estado = "Divorciado"; break;
                case 3: estado = "Viudo"; break;
                default: estado = "Codigo invalido"; break;
            }
            Console.WriteLine($"\nEstado civil: {estado}");
        }
    }
}
