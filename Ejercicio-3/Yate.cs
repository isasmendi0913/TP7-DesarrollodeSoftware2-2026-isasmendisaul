using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Yate : Barco
{
    private int potenciaCV;
    private int camarotes;

    public Yate(string matricula,
                double eslora,
                int anioFabricacion,
                int potenciaCV,
                int camarotes)
        : base(matricula, eslora, anioFabricacion)
    {
        this.potenciaCV = potenciaCV;
        this.camarotes = camarotes;
    }

    public override double CalcularModulo()
    {
        return base.CalcularModulo()
               + potenciaCV
               + camarotes;
    }
}