using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento
{
    class Produto
    {
        private string Nome {  get; set; }
        private decimal Preco { get; set; }


        public Produto(string nome , decimal preco)
        {
            Nome = nome;
            Preco = preco;
        }

        public Produto()
        {
            
        }


        public string AlterarNome(string nome)
        {                        
            if (nome == null)
            {
                return string.Empty;
            }

            return Nome;
        }
        
        
        
        public decimal AlterarPreco()
        {
            decimal precoProduto = 0;

            Console.WriteLine("Digite o preco do produto");
            precoProduto = decimal.Parse(Console.ReadLine());

            if (Preco < 0)
            {
                Console.WriteLine("Nao é possivel alterar");
            }
            else
            {
                precoProduto = Preco;
            }

            return precoProduto;
            
        }


    }
}
