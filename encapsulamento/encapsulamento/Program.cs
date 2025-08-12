using encapsulamento;
using encapsulamento.Herança;
using System;
using System.Collections.Generic;
using encapsulamento.Polimorfismo;
using encapsulamento.Abstracao;
using encapsulamento.Interface;

namespace encapsulamento
{
    class Program
    {
        static void Main(string[] args)
        {
            //Produto Produto = new Produto();


            //Console.WriteLine("Digite o nome do produto");
            //string nome = Console.ReadLine();
            //Produto.AlterarNome(nome);

            //List<Veiculo> veiculos = new List<Veiculo>()
            //{
            //    new Veiculo(TipoVelocidade.Km, 500),
            //    new VeiculoTerrestre(TipoVelocidade.Km, 500, 4),
            //    new VeiculoTerrestre(TipoVelocidade.Km, 500, 4),
            //    new VeiculoTerrestre(TipoVelocidade.Km, 500, 4),
            //    new VeiculoTerrestre(TipoVelocidade.Km, 500, 4),
            //    new Skate(TipoVelocidade.Km, 10, 4),
            //    new Moto(TipoVelocidade.Km, 120, 2)
            //};

            //foreach(var veiculo in veiculos)
            //{
            //Curiosidade: Como fazer metodo da classe filha funcionar sem virtual utilizando lista generica
            // if(veiculo is Skate)
            // {
            //     (veiculo as Skate).MostrarCaracteristicas();
            // }
            // else
            // {
            //     veiculo.MostrarCaracteristicas();
            // }
            //}

            //var veiculo = new VeiculoTerrestre(TipoVelocidade.Km, 50, 4);

            //veiculo.Mover();
            //veiculo.Buzinar();

            //veiculo.MostrarCaracteristicas();

            //var animal = new Gato();
            //var animal1 = new Cachorro();

            //animal.EmitirSom();
            //animal1.EmitirSom();
            //-------POLIMORFISMO SÓ EXISTE COM A EXISTENCIA DE HERANÇA-------
            //List<InstrumentoMusical> instrumentoMusicals = new List<InstrumentoMusical>()
            //{
            //    new InstrumentoMusical(),
            //    new Piano(),
            //    new Tambor(),
            //    new Violao(),
            //    new Piano(),
            //    new Tambor(),
            //    new Violao()
            //};

            //foreach (var instrument in instrumentoMusicals)
            //{
            //    instrument.Tocar();
            //}

            //InstrumentoMusical[] instrumentosMusicals = new InstrumentoMusical[3];
            //instrumentoMusicals[0] = new Violao();
            //instrumentoMusicals[1] = new Piano();
            //instrumentoMusicals[2] = new Tambor();

            //for (int i = 0; i < instrumentosMusicals.Length; i++)
            //{
            //    instrumentosMusicals[i].Tocar();
            //}

            //var formas = new List<FormaGeometrica>
            //{
            //    new Circulo(5)
            //};

            //foreach(var geometrica in formas)
            //{
            //    Console.WriteLine(geometrica);
            //}

            //formas.ToString();

            //var formas = new List<FormaGeometrica>
            //{
            //    new Retangulo(5,4),
            //    new Triangulo(5,3,7),
            //    new Circulo(5)
            //};

            //foreach (var forma in formas)
            //{
            //    Console.WriteLine(forma.ToString());
            //}

            var logando = new UsuarioSistema();

            logando.OpcoesLogin();


        }
    }
}