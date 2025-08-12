using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Herança
{
    internal class VeiculoTerrestre : Veiculo
    {


        public int NumeroRodas { get; set; }
        public VeiculoTerrestre(TipoVelocidade tipoVelocidade, int velocidade, int numeroRodas) : base(tipoVelocidade, velocidade)
        {
            NumeroRodas = numeroRodas;
        }

        

        public void Buzinar()
        {
            Console.WriteLine("Biiiiii");
        }

        public override void MostrarCaracteristicas()
        {
            Console.WriteLine("Dados do veiculo terrestre:\n");

            //base.MostrarCaracteristicas(); Opcional - chamar a base.
            Console.WriteLine($"Numero de rodas: {NumeroRodas}");
        }


    }
}
