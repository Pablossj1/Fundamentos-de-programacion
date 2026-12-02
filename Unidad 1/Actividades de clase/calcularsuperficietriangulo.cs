using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese X1 del punto P1: ");
        double.TryParse(Console.ReadLine(), out double x1);
        Console.Write("Ingrese Y1 del punto P1: ");
        double.TryParse(Console.ReadLine(), out double y1);

        Console.Write("Ingrese X2 del punto P2: ");
        double.TryParse(Console.ReadLine(), out double x2);
        Console.Write("Ingrese Y2 del punto P2: ");
        double.TryParse(Console.ReadLine(), out double y2);

        Console.Write("Ingrese X3 del punto P3: ");
        double.TryParse(Console.ReadLine(), out double x3);
        Console.Write("Ingrese Y3 del punto P3: ");
        double.TryParse(Console.ReadLine(), out double y3);

        double area = 0.5 * Math.Abs(x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2));

        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"La superficie (área) del triángulo es: {area:F2}");
    }
}
