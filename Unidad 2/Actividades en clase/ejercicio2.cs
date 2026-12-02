using System;

class Ejercicio2
{
    static void Main()
    {
        Console.WriteLine("Introduce longitud (X), ancho (Y) y espesor (N):");
        double X = Convert.ToDouble(Console.ReadLine());
        double Y = Convert.ToDouble(Console.ReadLine());
        double N = Convert.ToDouble(Console.ReadLine());

        double volumen = X * Y * N;

        Console.WriteLine("Cemento: " + (volumen * 350) + " kg");
        Console.WriteLine("Arena: " + (volumen * 0.55) + " m3");
        Console.WriteLine("Grava: " + (volumen * 0.84) + " m3");
        Console.WriteLine("Agua: " + (volumen * 180) + " litros");
    }
}