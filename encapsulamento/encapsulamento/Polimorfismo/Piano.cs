using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Polimorfismo
{
    internal class Piano : InstrumentoMusical
    {
        private const string NOME_INSTRUMENTO = "Piano";
        public Piano(string nome = NOME_INSTRUMENTO) : base(nome)
        {
        }

        public override void Tocar()
        {
            base.Tocar();
            
        }
    }
}
