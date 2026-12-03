namespace FundamentosProgramacion.cap04_selectiva_multiple
{
/// <summary>
/// Problema 36: Precio a pagar según producto (1..3) y calidad (1..3).
/// </summary>
using System;

public class Problema36 {
    public static void Main(string[] args) {
        Console.Write("Calidad: ");
        int c = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Producto: ");
        int p = int.Parse(Console.ReadLine() ?? "0");
        int precio = 0;
        switch (c) {
            case 1:
                switch (p) {
                    case 1: precio = 5000; break;
                    case 2: precio = 4500; break;
                    case 3: precio = 4000; break;
                }
                break;
            case 2:
                switch (p) {
                    case 1: precio = 4500; break;
                    case 2: precio = 4000; break;
                    case 3: precio = 3500; break;
                }
                break;
            case 3:
                switch (p) {
                    case 1: precio = 4000; break;
                    case 2: precio = 3500; break;
                    case 3: precio = 3000; break;
                }
                break;
        }
        Console.WriteLine($"\nPrecio: {precio}");
    }
}
}
