using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulamento.Interface
{
    internal class UsuarioSistema : IAutenticavel
    {
        private const string USUARIO_PADRAO = "Danyel";
        private const string SENHA_PADRAO = "123456";
        public string Usuario { get; set; }
        public string Senha { get; set; }

        public UsuarioSistema(string usuario, string senha)
        {
            Usuario = usuario;
            Senha = senha;
        }

        public UsuarioSistema()
        {

        }

        public void OpcoesLogin()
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

            }

            OpcoesLogin();

        }


        public void Autenticar()
        {
            Console.WriteLine("Digite seu usuario");
            Usuario = Console.ReadLine();


            Console.WriteLine("Digite sua senha");
            Senha = Console.ReadLine();

            if (Usuario == null || Usuario != USUARIO_PADRAO || Senha == null || Senha != SENHA_PADRAO)
            {
                Console.WriteLine("Login não permitido");
            }
            else
            {
                Console.WriteLine("Login efetuado com sucesso!!");
            }
        }

        public void Deslogar()
        {
            Console.WriteLine("Pressione esc para deslogar");



            if (Console.ReadKey().Key == ConsoleKey.Escape)
            {
                Console.WriteLine("\nDeslogando...");
                Environment.Exit(0);
            }
        }
    }
}




