using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
class Lavadora : Electrodomestico
{
    private double carga;

    public Lavadora() : base()
    {
        carga = 5;
    }

    public Lavadora(double carga,
                    double precio,
                    string color,
                    char consumo,
                    double peso)
        : base(precio, color, consumo, peso)
    {
        this.carga = carga;
    }

    public double GetCarga()
    {
        return carga;
    }

    public void SetCarga(double carga)
    {
        this.carga = carga;
    }
    public override double PrecioFinal()
    {
        double precioFinal = base.PrecioFinal();

        if (carga > 30)
        {
            precioFinal += 500;
        }

        return precioFinal;
    }
}
}
