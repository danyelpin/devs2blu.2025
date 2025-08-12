using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Interface
{
    internal class UsuarioSistemaMelhorado : IAutenticavel
    {
        private bool _Autenticado = false;
        private string _UsuarioLogado = " ";
        public string Usuario { get; set; }
        public string Senha { get; set; }

        static List<UsuarioSistemaMelhorado> Cadastros = new List<UsuarioSistemaMelhorado>()
        {
            new UsuarioSistemaMelhorado("Danyel", "123456"),
            new UsuarioSistemaMelhorado("Jose", "1234"),
            new UsuarioSistemaMelhorado("Ana", "4321"),
            new UsuarioSistemaMelhorado("Maria", "12345678")
        };

        public UsuarioSistemaMelhorado(string usuario, string senha)
        {
            Usuario = usuario;
            Senha = senha;

        }

        
        public void OpcoesLogin()
        {
            while (true)
            {
                int entrada;

                Console.WriteLine("Digite um dos numeros das opcoes abaixo");
                Console.WriteLine("1 - Faca seu login");
                Console.WriteLine("2 - Deseja sair");

                entrada = int.Parse(Console.ReadLine());


                switch (entrada)
                {
                    case 1:
                        Autenticar();
                        break;
                    case 2:
                        Deslogar();
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }
        
        
        public void Autenticar()
        {
            
            Console.WriteLine("Digite seu usuario");
            string user = Console.ReadLine();


            Console.WriteLine("Digite sua senha");
            string pass = Console.ReadLine();
            
            

            foreach (var cadastro in Cadastros)
            {
                if (user == cadastro.Usuario && pass == cadastro.Senha)
                {
                    _Autenticado = true;
                    _UsuarioLogado = user;
                    break;
                }
            }

            if (_Autenticado == true)
            {
                Console.WriteLine($"Usuario {_UsuarioLogado} autenticado ");
            }
            else
            {
                Console.WriteLine("Usuario ou senha nao cadastrado");
            }
            
        }

        public void Deslogar()
        {
            if (_Autenticado != true)
            {
                Console.WriteLine("Nao e possivel deslogar");
                return;
            }
            


            Console.WriteLine("Pressione Tab para deslogar.");

            if (Console.ReadKey().Key == ConsoleKey.Tab)
            { 
                Console.WriteLine($"\nUsuário '{_UsuarioLogado}' deslogado com sucesso.");
                _Autenticado = false;
                _UsuarioLogado = "";
            }
            else
            {
                Console.WriteLine("\nOperação cancelada.");
            }
            
        }
    }
}
