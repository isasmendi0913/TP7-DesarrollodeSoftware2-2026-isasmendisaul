using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
// Clase derivada Perro que hereda de Animal
class Perro : Animal
{
    // Constructor de la clase Perro que llama al constructor de la clase base Animal
    public Perro(string nombre, string alimento,
                 int edad, string raza)
        : base(nombre, alimento, edad, raza)
    {
    }
    // Sobrescritura del método Alimentarse para mostrar un mensaje específico para los perros
    public override void Alimentarse()
    {
        Console.WriteLine($"El perro {nombre} come {alimento}");
    }
}