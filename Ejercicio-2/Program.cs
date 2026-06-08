using System;

class Program
{
    static void Main()
    {
        Lavadora lavadora =
            new Lavadora(
                35,
                10000,
                "blanco",
                'A',
                40);

        Televisor televisor =
            new Televisor(
                50,
                true,
                15000,
                "negro",
                'B',
                30);

        Console.WriteLine("LAVADORA");
        Console.WriteLine(
            $"Precio Final: ${lavadora.PrecioFinal()}");

        Console.WriteLine();

        Console.WriteLine("TELEVISOR");
        Console.WriteLine(
            $"Precio Final: ${televisor.PrecioFinal()}");
    }
}