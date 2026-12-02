using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el radio del cono: ");
        if (double.TryParse(Console.ReadLine(), out double radio))
        {
            Console.Write("Ingrese la generatriz del cono: ");
            if (double.TryParse(Console.ReadLine(), out double generatriz))
            {
                Console.Write("Ingrese la altura del cono: ");
                if (double.TryParse(Console.ReadLine(), out double altura))
                {
                    double areaBase = Math.PI * Math.Pow(radio, 2);
                    double areaLateral = Math.PI * radio * generatriz;
                    double areaTotal = areaBase + areaLateral;
                    double volumen = (areaBase * altura) / 3.0;

                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine($"Área de la base: {areaBase:F2}");
                    Console.WriteLine($"Área lateral: {areaLateral:F2}");
                    Console.WriteLine($"Área total: {areaTotal:F2}");
                    Console.WriteLine($"Volumen del cono: {volumen:F2}");
                }
                else { Console.WriteLine("Altura inválida."); }
            }
            else { Console.WriteLine("Generatriz inválida."); }
        }
        else { Console.WriteLine("Radio inválido."); }
    }
}
