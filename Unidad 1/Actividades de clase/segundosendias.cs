using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el número de días: ");
        if (double.TryParse(Console.ReadLine(), out double dias))
        {
            double segundos = dias * 24 * 60 * 60;

            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"{dias} día(s) equivalen a {segundos:N0} segundos.");
        }
        else
        {
            Console.WriteLine("Por favor, ingrese un número válido de días.");
        }
    }
}
