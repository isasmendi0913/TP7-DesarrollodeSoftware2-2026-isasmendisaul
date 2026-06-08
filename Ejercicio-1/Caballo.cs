using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
// Clase derivada Caballo que hereda de Animal
class Caballo : Animal
{
    // Constructor de la clase Caballo que llama al constructor de la clase base Animal
    public Caballo(string nombre, string alimento,
                   int edad, string raza)
        : base(nombre, alimento, edad, raza)
    {
    }
    // Sobrescritura del método Alimentarse para mostrar un mensaje específico para los caballos
    public override void Alimentarse()
    {
        Console.WriteLine($"El caballo {nombre} come {alimento}");
    }
}