using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

class Electrodomestico
{
    protected double precio;
    protected string color;
    protected char consumoEnergetico;
    protected double peso;

    // Constructor vacío
    public Electrodomestico()
    {
        precio = 1000;
        color = "blanco";
        consumoEnergetico = 'F';
        peso = 5;
    }

    // Constructor completo
    public Electrodomestico(double precio,
                            string color,
                            char consumoEnergetico,
                            double peso)
    {
        this.precio = precio;
        this.color = ComprobarColor(color);
        this.consumoEnergetico =
            ComprobarConsumoEnergetico(consumoEnergetico);
        this.peso = peso;
    }

    // Getters
    public double GetPrecio()
    {
        return precio;
    }

    public string GetColor()
    {
        return color;
    }

    public char GetConsumoEnergetico()
    {
        return consumoEnergetico;
    }

    public double GetPeso()
    {
        return peso;
    }

    // Setters
    public void SetPrecio(double precio)
    {
        this.precio = precio;
    }

    public void SetColor(string color)
    {
        this.color = color;
    }

    public void SetConsumoEnergetico(char consumoEnergetico)
    {
        this.consumoEnergetico = consumoEnergetico;
    }

    public void SetPeso(double peso)
    {
        this.peso = peso;
    }
    private char ComprobarConsumoEnergetico(char letra)
    {
        letra = Char.ToUpper(letra);

        if (letra >= 'A' && letra <= 'F')
        {
            return letra;
        }

        return 'F';
    }
    private string ComprobarColor(string color)
    {
        color = color.ToLower();

        if (color == "blanco" ||
            color == "negro" ||
            color == "rojo" ||
            color == "azul" ||
            color == "gris")
        {
            return color;
        }

        return "blanco";
    }
    public virtual double PrecioFinal()
    {
        double precioFinal = precio;

        switch (consumoEnergetico)
        {
            case 'A':
                precioFinal += 1000;
                break;

            case 'B':
                precioFinal += 800;
                break;

            case 'C':
                precioFinal += 600;
                break;

            case 'D':
                precioFinal += 500;
                break;

            case 'E':
                precioFinal += 300;
                break;

            default:
                precioFinal += 100;
                break;
        }
        if (peso >= 1 && peso <= 19)
        {
            precioFinal += 100;
        }
        else if (peso >= 20 && peso <= 49)
        {
            precioFinal += 500;
        }
        else if (peso >= 50 && peso <= 79)
        {
            precioFinal += 800;
        }
        else
        {
            precioFinal += 1000;
        }

        return precioFinal;
    }
}
    