using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Animal
{   //Atributos comunes a todos los animales
    protected string nombre;
    protected string alimento;
    protected int edad;
    protected string raza;
    //Constructor de la clase animal
    public Animal(string nombre, string alimento,
                  int edad, string raza)
    {
        this.nombre = nombre;
        this.alimento = alimento;
        this.edad = edad;
        this.raza = raza;
    }
    //metodo virtual para que las clases derivadas puedan sobreescribirlo
    public virtual void Alimentarse()
    {
        Console.WriteLine($"{nombre} se alimenta de {alimento}");
    }
}