using System;

class Ejercicio1
{
    static void Main()
    {
        int ciclo = 0;

        Console.WriteLine("introduce el valor de divisor");
        int divisor = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("indroduce el valor del dividendo");
        int dividendo = Convert.ToInt32(Console.ReadLine());
        int residuo = dividendo;

        while (residuo >= divisor)
        {
            residuo = residuo - divisor;
            ciclo = ciclo + 1;
        }

        Console.WriteLine("el cociente " + ciclo + " residuo " + residuo);
    }
}