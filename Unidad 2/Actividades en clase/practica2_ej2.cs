using System;

class Ejercicio2
{
    static void Main()
    {
        Console.WriteLine("Introduce el primer numero");
        int numero1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Introduce el segundo numero");
        int numero2 = Convert.ToInt32(Console.ReadLine());

        if (numero1 == numero2)
        {
            Console.WriteLine("los numeros " + numero1 + " , " + numero2 + " son iguales");
        }
        else
        {
            if (numero1 > numero2)
            {
                Console.WriteLine(numero1 + " es el mayor de los dos");
            }
            else
            {
                Console.WriteLine(numero2 + " es el mayor de los dos");
            }
        }
    }
}