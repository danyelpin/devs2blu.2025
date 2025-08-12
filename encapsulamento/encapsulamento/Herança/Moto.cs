using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Herança
{
    internal class Moto : VeiculoTerrestre
    {
        public Moto(TipoVelocidade tipoVelocidade, int velocidade, int numeroRodas) : base(tipoVelocidade, velocidade, numeroRodas)
        {

        }


        public void MostrarCaracteristicas()
        {
            Console.WriteLine("Dados da moto:\n");

            //base.MostrarCaracteristicas(); Opcional - chamar a base.
        }
    }
}
