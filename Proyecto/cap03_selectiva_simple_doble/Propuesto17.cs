/// <summary>
/// Propuesto 17: Calcular saldo actual según movimiento de retiro o depósito
/// </summary>
using System;

namespace FundamentosProgramacion.cap03_selectiva_simple_doble
{
    public class Propuesto17
    {
        public static void Main(string[] args)
        {
            Console.Write("Ingrese el saldo anterior: ");
            double saldoAnterior = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ingrese el tipo de movimiento ('R' retiro, 'D' depósito): ");
            string tipo = (Console.ReadLine() ?? "").Trim().ToUpper();
            Console.Write("Ingrese el monto de la transacción: ");
            double monto = double.Parse(Console.ReadLine() ?? "0");
            if (tipo == "R")
            {
                double saldoActual = saldoAnterior - monto;
                Console.WriteLine($"Saldo actual: {saldoActual:F2}");
            }
            else if (tipo == "D")
            {
                double saldoActual = saldoAnterior + monto;
                Console.WriteLine($"Saldo actual: {saldoActual:F2}");
            }
            else
            {
                Console.WriteLine("Tipo de movimiento no válido.");
            }
        }
    }
}
