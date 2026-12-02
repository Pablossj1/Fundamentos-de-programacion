using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la cantidad de capital inicial: ");
        if (double.TryParse(Console.ReadLine(), out double capital))
        {
            Console.Write("Ingrese la tasa de interés vigente (ej. 5 para 5%): ");
            if (double.TryParse(Console.ReadLine(), out double tasa))
            {
                double interes = capital * (tasa / 100.0);
                double total = capital + interes;

                Console.WriteLine("----------------------------------------");
                Console.WriteLine($"Interés ganado: ${interes:F2}");
                Console.WriteLine($"Monto total acumulado: ${total:F2}");
            }
            else
            {
                Console.WriteLine("Tasa de interés inválida.");
            }
        }
        else
        {
            Console.WriteLine("Capital inicial inválido.");
        }
    }
}
