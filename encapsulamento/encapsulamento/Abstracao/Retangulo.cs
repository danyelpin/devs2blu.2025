using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Abstracao
{
    internal class Retangulo : FormaGeometrica
    {
        private const int FATOR_MULT = 2;
        public double Base;
        public double Altura;

        public Retangulo(double bases, double altura)
        {
            Base = bases;
            Altura = altura;
        }

        public override double CalcularPerimetro()
        {
            return FATOR_MULT * (Base + Altura);
        }

        public override double CalcularArea()
        {
            return Base*Altura;
        }

    }
}
