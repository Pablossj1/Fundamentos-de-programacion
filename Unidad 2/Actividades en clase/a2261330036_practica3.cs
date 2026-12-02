using System;

class amatricula_Ejercicio1
{
    static void Main()
    {
        int Lbarda = 5, Abarda = 2;
        int Areabarda = Lbarda * Abarda;

        Console.WriteLine("introduce la altura del ladrillo");
        double Aladrillo = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("introduce longitud del ladrillo");
        double Lladrillo = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("introduce la ancho de la junta vertical");
        double Ajuntav = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("introduce la altura de la junta horizontal");
        double Anjuntah = Convert.ToDouble(Console.ReadLine());

        double NL = Areabarda / ((Aladrillo + Anjuntah) * (Lladrillo + Ajuntav));
        Console.WriteLine("el numero de ladrillos obtenido " + NL);
    }
}