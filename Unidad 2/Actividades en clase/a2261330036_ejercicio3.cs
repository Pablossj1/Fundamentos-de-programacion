using System;

class amatricula_Ejercicio3
{
    static void Main()
    {
        Console.WriteLine("Introduce el tiempo del recorrido en horas");
        double tiempo = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Introduce la velocidad promedio km / h");
        double velocidad = Convert.ToDouble(Console.ReadLine());

        double distancia = velocidad * tiempo;

        Console.WriteLine("la distancia recorrida fue " + distancia + " km");
    }
}