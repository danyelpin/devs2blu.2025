using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Polimorfismo
{
    internal class Tambor : InstrumentoMusical
    {
        private const string NOME_INSTRUMENTO = "Tambor";
        private const string SOM_PADRAO = "bum";
        public string som { get; set; }
        public Tambor(string nome = NOME_INSTRUMENTO, string som = SOM_PADRAO) : base(nome)
        {
            this.som = som;
        }

        public override void Tocar()
        {
            
            Console.WriteLine($"O som do {Nome} é {som}");
            
        }
    }
}
