/// <summary>
/// Propuesto 28: Determinar el monto por utilidades según tiempo de servicio y cargo.
/// </summary>
using System;

namespace FundamentosProgramacion.cap04_selectiva_multiple
{
    public class Propuesto28
    {
        public static void Main(string[] args)
        {
            Console.Write("Anios de servicio: ");
            int anios = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Cargo (A=Administrador, C=Contador, E=Empleado): ");
            string cargo = (Console.ReadLine() ?? "").Trim().ToUpper();

            int monto = 0;
            switch (cargo)
            {
                case "A":
                    if (anios <= 2) monto = 2000;
                    else if (anios <= 5) monto = 2500;
                    else if (anios <= 8) monto = 3000;
                    else monto = 4000;
                    break;
                case "C":
                    if (anios <= 2) monto = 1500;
                    else if (anios <= 5) monto = 2000;
                    else if (anios <= 8) monto = 2500;
                    else monto = 3500;
                    break;
                case "E":
                    if (anios <= 2) monto = 1000;
                    else if (anios <= 5) monto = 1500;
                    else if (anios <= 8) monto = 2000;
                    else monto = 1500;
                    break;
            }
            Console.WriteLine($"\nMonto de utilidades: {monto}");
        }
    }
}
