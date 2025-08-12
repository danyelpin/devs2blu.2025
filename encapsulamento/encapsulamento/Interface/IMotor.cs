using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Interface
{
    public interface IMotor
    {
        double Temperatura { get; }

        void Ligar();

        void Desligar();
    }
}
