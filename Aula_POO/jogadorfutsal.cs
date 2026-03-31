using System;
using System.Collections.Generic;
using System.Text;

namespace Aula_POO
{
    internal class jogadorfutsal : Jogador
    {
        public String nome;
        public int idade;
        public int gols;
        public double peso;
        public double altura;
        public String time;
        public String posicao;
        protected override void CadastrarJogador()
        {
            Console.Clear();
            Console.WriteLine("INSIRA O NOME DO JOGADOR");
                nome = Console.ReadLine();

            Console.WriteLine("INSIRA A IDADE DO JOGADOR");
                idade = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("INSIRA A QUANTIDADE DE GOLS DO JOGADOR");
                gols = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("insira o peso do jogaodr");
                peso = Convert.ToDouble (Console.ReadLine());

            Console.WriteLine("insira a altura do jogadotr");
                altura = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("insira o time");
                time = Console.ReadLine();

            Console.WriteLine("insira a posição do jogador");
                posicao = Console.ReadLine();

            Console.Clear();
            Console.WriteLine(" O jogador" + nome + "possui" + idade + "anos e marcou " + gols + "jogando na possição" + posicao + "pelo time" + time + ".");
            Console.WriteLine("Dados técinicos:");
            Console.WriteLine("Nome" + nome);
            Console.WriteLine("peso:" + peso);
            Console.WriteLine("Altura:" + altura);
        }
        public void chamarcadastro()
        {
            CadastrarJogador();
        }
    }
}
