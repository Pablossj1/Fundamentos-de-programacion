using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingresa la base: ");
        double baseTriangulo = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingresa la altura: ");
        double altura = Convert.ToDouble(Console.ReadLine());

        double area = (baseTriangulo * altura) / 2;
        Console.WriteLine($"El área es: {area}");
    }
}
