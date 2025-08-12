using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Interface
{
    internal interface IAutenticavel
    {
        string Usuario { get; set; }
        string Senha { get; set; }

        void Autenticar();

        void Deslogar();

    }
}
