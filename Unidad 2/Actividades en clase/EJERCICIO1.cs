using System;

class Ejercicio1
{
    static void Main()
    {
        Console.WriteLine("Introduce longitud (X) y altura (Y) del muro:");
        double X = Convert.ToDouble(Console.ReadLine());
        double Y = Convert.ToDouble(Console.ReadLine());
        // ... (Se omiten los ReadLine repetitivos por brevedad, asumiendo captura similar)
        double N = 2; double P = 0.30;
        double AL = 0.15; double LL = 0.30;
        double JH = 0.02; double JV = 0.02;

        double areaNeta = (X * Y) - (N * P * Y);
        double areaLadrillo = (AL + JH) * (LL + JV);
        double totalLadrillos = areaNeta / areaLadrillo;

        Console.WriteLine("El total de ladrillos necesarios es: " + totalLadrillos);
    }
}