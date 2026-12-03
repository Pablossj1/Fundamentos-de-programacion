/// <summary>
/// Propuesto 25: Política de descuento al sueldo según Tipo de Tarjeta y Sexo. Calcular monto de descuento y sueldo neto.
/// </summary>
using System;

namespace FundamentosProgramacion.cap04_selectiva_multiple
{
    public class Propuesto25
    {
        public static void Main(string[] args)
        {
            Console.Write("Tipo de tarjeta (O=Obrero, E=Empleado): ");
            string tipo = (Console.ReadLine() ?? "").Trim().ToUpper();
            Console.Write("Sexo (H=Hombre, M=Mujer): ");
            string sexo = (Console.ReadLine() ?? "").Trim().ToUpper();
            Console.Write("Sueldo: ");
            double sueldo = double.Parse(Console.ReadLine() ?? "0");

            double porcentaje = 0.0;
            switch (tipo)
            {
                case "O":
                    if (sexo == "H") porcentaje = 0.15;
                    else if (sexo == "M") porcentaje = 0.10;
                    break;
                case "E":
                    if (sexo == "H") porcentaje = 0.20;
                    else if (sexo == "M") porcentaje = 0.15;
                    break;
            }

            double descuento = sueldo * porcentaje;
            double sueldoNeto = sueldo - descuento;
            Console.WriteLine($"\nDescuento: {descuento:F2}");
            Console.WriteLine($"Sueldo neto: {sueldoNeto:F2}");
        }
    }
}
