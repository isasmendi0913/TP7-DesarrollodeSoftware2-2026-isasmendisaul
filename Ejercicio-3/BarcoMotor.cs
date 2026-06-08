using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class BarcoMotor : Barco
{
    private int potenciaCV;

    public BarcoMotor(string matricula,
                      double eslora,
                      int anioFabricacion,
                      int potenciaCV)
        : base(matricula, eslora, anioFabricacion)
    {
        this.potenciaCV = potenciaCV;
    }

    public override double CalcularModulo()
    {
        return base.CalcularModulo() + potenciaCV;
    }
}