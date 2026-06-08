using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Velero : Barco
{
    private int mastiles;

    public Velero(string matricula,
                  double eslora,
                  int anioFabricacion,
                  int mastiles)
        : base(matricula, eslora, anioFabricacion)
    {
        this.mastiles = mastiles;
    }

    public override double CalcularModulo()
    {
        return base.CalcularModulo() + mastiles;
    }
}