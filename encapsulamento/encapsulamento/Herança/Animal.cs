using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Herança
{
    internal class Animal
    {
        //public TipoSom TipodoSom { get; set; }
        //private const string SOM_PADRAO = "PUFF";
        public string Nome { get; set; }

        //private string Som { get; set; }
        public string TipoSom { get; set; }

        //public Animal(TipoSom tipoSom)
        //{
        //    TipodoSom = tipoSom;
        //}

        //public Animal(string nome, string som = SOM_PADRAO)
        //{
        //    Nome = nome;
        //    Som = som;
        //    Som = "PUFF";  
        //}
        public Animal(string tipoSom)
        {
            TipoSom = tipoSom;
        }


        public virtual void EmitirSom()
        {
            Console.WriteLine($"O animal esta emitindo um som: {TipoSom} \n");
        }

        //public void EmitirSom()
        //{
        //   Console.WriteLine($"O {Nome} esta tentando emitir som: ");

        //    Thread.Sleep( 800 );

        //    Console.Write(".");
        //    Thread.Sleep(800);

        //    Console.Write(".");
        //    Thread.Sleep(800);

        //    Console.Write(".");
        //    Console.Write($"{Som}");
        //}
    }
}
