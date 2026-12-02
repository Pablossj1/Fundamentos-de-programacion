using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la cantidad de capital a invertir: ");
        if (double.TryParse(Console.ReadLine(), out double capital))
        {
            
            double ganancia = capital * 0.02;
            double total = capital + ganancia;

            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Dinero ganado por intereses: ${ganancia:F2}");
            Console.WriteLine($"Monto total después de un mes: ${total:F2}");
        }
        else
        {
            Console.WriteLine("Por favor, ingrese un valor numérico válido.");
        }
    }
}