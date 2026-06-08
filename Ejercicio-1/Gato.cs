using Ejercicio_1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
// Clase derivada Gato que hereda de Animal
class Gato : Animal
{
    // Constructor de la clase Gato que llama al constructor de la clase base Animal
    public Gato(string nombre, string alimento,
                int edad, string raza)
        : base(nombre, alimento, edad, raza)
    {
    }
    // Sobrescritura del método Alimentarse para mostrar un mensaje específico para los gatos
    public override void Alimentarse()
    {
        Console.WriteLine($"El gato {nombre} come {alimento}");
    }
}