using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Abstracao
{
    internal class Triangulo : FormaGeometrica
    {
        private const int FATOR_DIVISAO = 2;
        public double Base;
        public double Altura;
        public double Lado;

        public Triangulo(double bases, double altura, double lado)
        {
            Base = bases;
            Altura = altura;
            Lado = lado;
        }

        public override double CalcularPerimetro()
        {
            return Base + Altura + Lado;
        }

        public override double CalcularArea()
        {
            return Base * Altura / FATOR_DIVISAO;
        }

    }
}
