using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la longitud del lado del cubo: ");
        if (double.TryParse(Console.ReadLine(), out double lado))
        {
            double ab = Math.Pow(lado, 2);
            double al = 4 * Math.Pow(lado, 2);
            double at = 6 * Math.Pow(lado, 2);
            double v = Math.Pow(lado, 3);

            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Área de la base (AB): {ab:F2}");
            Console.WriteLine($"Área lateral (AL): {al:F2}");
            Console.WriteLine($"Área total (AT): {at:F2}");
            Console.WriteLine($"Volumen (V): {v:F2}");
        }
        else
        {
            Console.WriteLine("Por favor, ingrese un valor válido para el lado.");
        }
    }
}