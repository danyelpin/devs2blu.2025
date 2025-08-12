using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace encapsulamento.Polimorfismo
{
    internal class Violao : InstrumentoMusical
    {
        private const string NOME_INSTRUMENTO = "Violao";
        public Violao(string nome = NOME_INSTRUMENTO) : base(nome)
        {
        }

        public override void Tocar()
        {
            base.Tocar();

        }
    }
}
