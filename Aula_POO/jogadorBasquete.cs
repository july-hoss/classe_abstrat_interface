using System;
using System.Collections.Generic;
using System.Text;

namespace Aula_POO
{
    internal class jogadorBasquete : Jogador
    {
        public String nome;
        public int idade;
        public int doisPontos;
        public int tresPontos;
        public int Pontos;
        public double altura;
        protected override void CadastrarJogador()
        {
            Console.Clear();
            Console.WriteLine("INSIRA O NOME DO JOGADOR");
            nome = Console.ReadLine();

            Console.WriteLine("INSIRA A IDADE DO JOGADOR");
            idade = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("INSIRA A QUANTIDADE DE DOIS PONTOS DO JOGADOR");
            doisPontos = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("insira a quantidade de tres pontos do jogador");
            tresPontos = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("insira o sua altura");
            altura = Convert.ToDouble(Console.ReadLine());

            Console.Clear();
            Console.WriteLine(" O jogador" + nome + "possui" + idade + " tem" + altura + "e pontuou " + Pontos + ".");
            Console.WriteLine("Dados técinicos:");
            Console.WriteLine("Nome" + nome);
            Console.WriteLine("Idade" + idade);
            Console.WriteLine("Altura:" + altura);
            calcularPontos();
        }
        public void chamarcadastro()
        {
            CadastrarJogador();
        }

        public void calcularPontos()
        {
            Pontos = (doisPontos) * 2 + (tresPontos * 2);
            Console.WriteLine(Pontos);
        } 
    }
}
