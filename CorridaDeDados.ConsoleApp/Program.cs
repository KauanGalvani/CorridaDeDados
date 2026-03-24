using System.Security.Cryptography;

namespace CorridaDeDados.ConsoleApp
{
    class Program
    {

        static void Main(string[] args)
        {
            const int limiteLinhaDeChegada = 30;
            const int bonusAvanco = 3;
            const int recuoPenalidade = 2;

            ExecutarPartida(limiteLinhaDeChegada, bonusAvanco, recuoPenalidade);
        }

        static void IniciarPartida()
        {
            Jogador.posicao = 0;
            Computador.posicao = 0;
        }
        static void Cabecalho() // cabeçalho jogo 
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine("Jogo de dados");
            Console.WriteLine("---------------------------");
            Console.WriteLine("");
        }

        static bool JogadorDesejaContinuar()
        {
            Console.WriteLine("Deseja continuar? S/N");
            string? opContinuar = Console.ReadLine()?.ToUpper();

            if (opContinuar != "S")
                return false;

            return true;
        }


        static void ExecutarPartida(int limiteLinhaDeChegada, int bonusAvanco, int recuoPenalidade)
        {
            Cabecalho();

            while (true)
            {
                IniciarPartida();

                while (true)
                {
                    Jogador.ExecutarRodada();

                    if (Jogador.Venceu())
                        break;

                    Computador.ExecutarRodada();

                    if (Computador.Venceu())
                        break;
                }

                if (!JogadorDesejaContinuar())
                    break;
            }
        }
    }
}