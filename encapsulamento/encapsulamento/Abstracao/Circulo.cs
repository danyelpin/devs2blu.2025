using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Abstracao
{
    internal class Circulo : FormaGeometrica
    {
        private const int FATOR_MULT = 2;
        public double Raio { get; set; }

        public Circulo(double raio) 
        {
           Raio = raio;
        }

        public override double CalcularArea()
        {
            return Math.PI * Raio * Raio;
        }

        public override double CalcularPerimetro()
        {
            return FATOR_MULT * Math.PI * Raio;
        }
    }
}
