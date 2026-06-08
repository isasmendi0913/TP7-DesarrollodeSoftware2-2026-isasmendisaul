using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

class Alquiler
{
    private string nombreCliente;
    private string documento;
    private DateTime fechaAlquiler;
    private DateTime fechaDevolucion;
    private int posicionAmarre;
    private Barco barco;

    public Alquiler(string nombreCliente,
                    string documento,
                    DateTime fechaAlquiler,
                    DateTime fechaDevolucion,
                    int posicionAmarre,
                    Barco barco)
    {
        this.nombreCliente = nombreCliente;
        this.documento = documento;
        this.fechaAlquiler = fechaAlquiler;
        this.fechaDevolucion = fechaDevolucion;
        this.posicionAmarre = posicionAmarre;
        this.barco = barco;
    }

    public double CalcularPrecio()
    {
        int dias =
            (fechaDevolucion - fechaAlquiler).Days;

        return dias * barco.CalcularModulo();
    }
}