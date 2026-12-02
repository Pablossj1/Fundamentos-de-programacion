using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el perímetro de la base (PER): ");
        if (double.TryParse(Console.ReadLine(), out double per))
        {
            Console.Write("Ingrese la apotema (APO): ");
            if (double.TryParse(Console.ReadLine(), out double apo))
            {
                Console.Write("Ingrese la altura del prisma (ALT): ");
                if (double.TryParse(Console.ReadLine(), out double alt))
                {
                    double ab = (per * apo) / 2.0;
                    double al = per * alt;
                    double at = (2 * ab) + al;
                    double vol = ab * alt;

                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine($"Área de la base (AB): {ab:F2}");
                    Console.WriteLine($"Área lateral (AL): {al:F2}");
                    Console.WriteLine($"Área total (AT): {at:F2}");
                    Console.WriteLine($"Volumen (VOL): {vol:F2}");
                }
                else { Console.WriteLine("Altura inválida."); }
            }
            else { Console.WriteLine("Apotema inválida."); }
        }
        else { Console.WriteLine("Perímetro inválido."); }
    }
}
