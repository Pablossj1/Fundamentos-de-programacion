using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el perímetro de la base: ");
        if (double.TryParse(Console.ReadLine(), out double per))
        {
            Console.Write("Ingrese la apotema: ");
            if (double.TryParse(Console.ReadLine(), out double apo))
            {
                Console.Write("Ingrese la altura del prisma: ");
                if (double.TryParse(Console.ReadLine(), out double alt))
                {
                    double ab = (per * apo) / 2.0;
                    double al = per * alt;
                    double at = (2 * ab) + al;

                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine($"Área de la base: {ab:F2}");
                    Console.WriteLine($"Área lateral: {al:F2}");
                    Console.WriteLine($"Área total: {at:F2}");
                }
                else { Console.WriteLine("Altura inválida."); }
            }
            else { Console.WriteLine("Apotema inválida."); }
        }
        else { Console.WriteLine("Perímetro inválido."); }
    }
}
