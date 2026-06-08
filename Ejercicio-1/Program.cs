using System;

class Program
{
    static void Main()
    {
        Animal perro =
            new Perro("Toby", "balanceado", 3, "Labrador");

        Animal gato =
            new Gato("Michi", "pescado", 2, "Siames");

        Animal caballo =
            new Caballo("Relámpago", "pasto", 5, "Criollo");

        perro.Alimentarse();
        gato.Alimentarse();
        caballo.Alimentarse();
    }
}