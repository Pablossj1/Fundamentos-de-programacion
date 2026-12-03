/// <summary>
/// Propuesto 23: Dados los operadores aritméticos (+, -, * y /), devuelva el nombre del operador (Suma, Resta, Multiplicación, División).
/// </summary>
using System;

namespace FundamentosProgramacion.cap04_selectiva_multiple
{
    public class Propuesto23
    {
        public static void Main(string[] args)
        {
            Console.Write("Operador (+, -, *, /): ");
            string op = (Console.ReadLine() ?? "").Trim();
            string nombre;
            switch (op)
            {
                case "+": nombre = "Suma"; break;
                case "-": nombre = "Resta"; break;
                case "*": nombre = "Multiplicacion"; break;
                case "/": nombre = "Division"; break;
                default: nombre = "Operador invalido"; break;
            }
            Console.WriteLine($"\nNombre del operador: {nombre}");
        }
    }
}
