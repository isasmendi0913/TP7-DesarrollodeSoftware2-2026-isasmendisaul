using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Barco
{
    protected string matricula;
    protected double eslora;
    protected int anioFabricacion;

    public Barco(string matricula,
                 double eslora,
                 int anioFabricacion)
    {
        this.matricula = matricula;
        this.eslora = eslora;
        this.anioFabricacion = anioFabricacion;
    }

    public string GetMatricula()
    {
        return matricula;
    }

    public double GetEslora()
    {
        return eslora;
    }

    public int GetAnioFabricacion()
    {
        return anioFabricacion;
    }

    // Módulo normal
    public virtual double CalcularModulo()
    {
        return eslora * 10;
    }
}