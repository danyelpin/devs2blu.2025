using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Herança
{
    internal class Gato : Animal
    {
        //public Gato(TipoSom tipoSom) : base(tipoSom)
        //{
        //}
        public Gato(string tipoSom = "MIAU MIAU") : base(tipoSom)
        {

        }

    }
}
