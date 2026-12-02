using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el largo de la pared (en metros): ");
        if (double.TryParse(Console.ReadLine(), out double largo))
        {
            Console.Write("Ingrese el alto de la pared (en metros): ");
            if (double.TryParse(Console.ReadLine(), out double alto))
            {
                double area = largo * alto;
                double arenaTotal = area * 0.5;

                Console.WriteLine("----------------------------------------");
                Console.WriteLine($"Área total de la pared: {area:F2} m²");
                Console.WriteLine($"Cantidad de arena necesaria: {arenaTotal:F2} m³");
            }
            else
            {
                Console.WriteLine("Valor de alto inválido.");
            }
        }
        else
        {
            Console.WriteLine("Valor de largo inválido.");
        }
    }
}
