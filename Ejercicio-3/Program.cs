using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("TIPO DE BARCO");
        Console.WriteLine("1 - Velero");
        Console.WriteLine("2 - Barco a Motor");
        Console.WriteLine("3 - Yate");

        int opcion = int.Parse(Console.ReadLine());

        Barco barco;

        switch (opcion)
        {
            case 1:

                barco =
                    new Velero(
                        "ABC123",
                        20,
                        2020,
                        3);

                break;

            case 2:

                barco =
                    new BarcoMotor(
                        "DEF456",
                        25,
                        2021,
                        150);

                break;

            default:

                barco =
                    new Yate(
                        "XYZ999",
                        30,
                        2023,
                        300,
                        5);

                break;
        }

        Alquiler alquiler =
            new Alquiler(
                "Juan Perez",
                "40111222",
                new DateTime(2026, 6, 1),
                new DateTime(2026, 6, 10),
                15,
                barco);

        Console.WriteLine();
        Console.WriteLine(
            $"Precio Final: ${alquiler.CalcularPrecio()}");
    }
}