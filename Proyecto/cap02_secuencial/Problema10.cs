namespace FundamentosProgramacion.cap02_secuencial
{
/// <summary>
/// Problema 10: Crear un programa que permita convertir una cantidad de segundos en horas, minutos y segundos.
/// </summary>
using System;

public class Problema10 {
    public static void Main(string[] args) {
        const int HORA = 3600;
        const int MINUTO = 60;
        Console.Write("Tiempo en segundos: ");
        int t = int.Parse(Console.ReadLine() ?? "0");
        int h = t / HORA;
        t = t % HORA;
        int m = t / MINUTO;
        int s = t % MINUTO;
        Console.WriteLine($"\nHora: {h}");
        Console.WriteLine($"Minuto: {m}");
        Console.WriteLine($"Segundo: {s}");
    }
}
}
