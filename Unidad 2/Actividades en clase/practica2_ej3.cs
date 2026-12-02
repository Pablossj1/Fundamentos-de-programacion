using System;

class Ejercicio3
{
    static void Main()
    {
        Console.WriteLine("Introduce el primer numero");
        int numero1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Introduce el segundo numero");
        int numero2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Introduce el tercer numero");
        int numero3 = Convert.ToInt32(Console.ReadLine());
        int resultado;

        if (numero1 < 0)
        {
            resultado = numero1 * numero2 * numero3;
        }
        else
        {
            resultado = numero1 + numero2 + numero3;
        }

        Console.WriteLine(resultado);
    }
}