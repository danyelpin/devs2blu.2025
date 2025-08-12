using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Herança
{
    internal class Skate : VeiculoTerrestre
    {
        public Skate(TipoVelocidade tipoVelocidade, int velocidade, int numeroRodas) : base(tipoVelocidade, velocidade, numeroRodas)
        {

        }



        public void MostrarCaracteristicas()
        {
            Console.WriteLine("Dados do skate:\n");

            //base.MostrarCaracteristicas(); Opcional - chamar a base.
        }
    }
}
