using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Polimorfismo
{
    internal class InstrumentoMusical
    {
        public const string INST_PADRAO = "não existente";
        public string Nome { get; set; }

        public InstrumentoMusical(string nome = INST_PADRAO)
        {
            Nome = nome;
        }

        public virtual void Tocar()
        {
            Console.Write($"O instrumentista esta tocando o instrumento {Nome} \n");
        }

    }
}
