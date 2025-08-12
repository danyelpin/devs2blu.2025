using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Herança
{
    internal class Cachorro : Animal
    {
        //public Cachorro(TipoSom tipoSom) : base(tipoSom)
        //{
        //}
        public Cachorro(string tipoSom = "AU AU AU") : base(tipoSom)
        {
        }
    }
}
