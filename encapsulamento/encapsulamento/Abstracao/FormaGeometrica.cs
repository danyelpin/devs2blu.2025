using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Abstracao
{
    internal abstract class FormaGeometrica
    {
        //CLASSE ABSTRACT O METODO É PUBLICO
        public abstract double CalcularArea();

        public abstract double CalcularPerimetro();

        public override string ToString()
        {
            return $"Objeto com perimetro de {CalcularPerimetro()} cm e area de {CalcularArea()} cm2";
        }
    }
}
