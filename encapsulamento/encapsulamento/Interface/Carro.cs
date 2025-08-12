using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Interface
{
    internal class Carro : IMotor
    {
        public double Temperatura { get; }

        public void Ligar()
        {
            Console.WriteLine("O carro esta ligando!");
        }

        public void Desligar()
        {
            Console.WriteLine("O carro desligou");
        }
    }
}
