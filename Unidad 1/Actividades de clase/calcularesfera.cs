using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el radio de la esfera: ");
        if (double.TryParse(Console.ReadLine(), out double radio))
        {
            double area = 4 * Math.PI * Math.Pow(radio, 2);
            double volumen = (4.0 / 3.0) * Math.PI * Math.Pow(radio, 3);

            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Área de la esfera: {area:F2}");
            Console.WriteLine($"Volumen de la esfera: {volumen:F2}");
        }
        else
        {
            Console.WriteLine("Por favor, ingrese un radio válido.");
        }
    }
}