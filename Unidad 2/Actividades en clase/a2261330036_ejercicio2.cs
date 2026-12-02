using System;

class amatricula_Ejercicio2
{
    static void Main()
    {
        Console.WriteLine("Introduce el valor del dollar");
        double vdolar = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Cuantos pesos vas a convertir");
        double pconvertir = Convert.ToDouble(Console.ReadLine());

        double ndolares = pconvertir / vdolar;

        Console.WriteLine(pconvertir + " pesos son " + ndolares + " dollares");
    }
}