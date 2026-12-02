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

        double lado1 = Math.Sqrt(Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2));
        double lado2 = Math.Sqrt(Math.Pow(x2 - x3, 2) + Math.Pow(y2 - y3, 2));
        double lado3 = Math.Sqrt(Math.Pow(x3 - x1, 2) + Math.Pow(y3 - y1, 2));

        double perimetro = lado1 + lado2 + lado3;

        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"Lado 1: {lado1:F2}");
        Console.WriteLine($"Lado 2: {lado2:F2}");
        Console.WriteLine($"Lado 3: {lado3:F2}");
        Console.WriteLine($"El perímetro del triángulo es: {perimetro:F2}");
    }
}