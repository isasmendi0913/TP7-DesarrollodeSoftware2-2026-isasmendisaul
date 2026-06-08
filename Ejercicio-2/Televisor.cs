using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Televisor : Electrodomestico
{
    private int resolucion;
    private bool sintonizadorTDT;

    public Televisor() : base()
    {
        resolucion = 20;
        sintonizadorTDT = false;
    }

    public Televisor(int resolucion,
                     bool sintonizadorTDT,
                     double precio,
                     string color,
                     char consumo,
                     double peso)
        : base(precio, color, consumo, peso)
    {
        this.resolucion = resolucion;
        this.sintonizadorTDT = sintonizadorTDT;
    }

    public int GetResolucion()
    {
        return resolucion;
    }

    public bool GetSintonizadorTDT()
    {
        return sintonizadorTDT;
    }
    public override double PrecioFinal()
    {
        double precioFinal = base.PrecioFinal();

        if (resolucion > 40)
        {
            precioFinal *= 1.30;
        }

        if (sintonizadorTDT)
        {
            precioFinal += 500;
        }

        return precioFinal;
    }
}