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


            while (true)
            {

                int posicaoJogador = 0;
                bool JogoEstaEmAndamento = true;
                while (JogoEstaEmAndamento)
                {
                    Console.WriteLine("---------------------------");
                    Console.WriteLine("Jogo de dados");
                    Console.WriteLine("---------------------------");
                    Console.WriteLine("");

                    Console.WriteLine("Precione ENTER para lançar o dado... ");
                    Console.ReadLine();
                    int resultado = RandomNumberGenerator.GetInt32(1, 7);

                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine($"O numero sorteado foi {resultado}");
                    Console.WriteLine("------------------------------------------");

                    posicaoJogador += resultado;

                    Console.WriteLine($"\nVocê está na posição {posicaoJogador} de {limiteLinhaDeChegada}");

                    if (posicaoJogador == 5 || posicaoJogador == 10 || posicaoJogador == 15 || posicaoJogador == 25)
                    {
                        Console.WriteLine($"\nEvento de avanço, você avançou {bonusAvanco} casas");
                        posicaoJogador += bonusAvanco;
                        Console.WriteLine($"\nVocê está na posição {posicaoJogador} de {limiteLinhaDeChegada}");
                    }

                    else if (posicaoJogador == 7 || posicaoJogador == 13 || posicaoJogador == 20)
                    {
                        Console.WriteLine($"\nEvento!, você retornou {recuoPenalidade} casas");
                        posicaoJogador -= recuoPenalidade;
                        Console.WriteLine($"\nVocê está na posição {posicaoJogador} de {limiteLinhaDeChegada}");
                    }

                    if (posicaoJogador >= limiteLinhaDeChegada)
                    {
                        Console.WriteLine("parabens vc alcançou a linha de chegada");
                        JogoEstaEmAndamento = false;
                    }


                    Console.ReadLine();
                    Console.WriteLine("Pressione ENter para continuar");
                    Console.ReadLine();
                }

                Console.WriteLine("Deseja continuar? S/N");
                string? opContinuar = Console.ReadLine()?.ToUpper();

                if (opContinuar != "S")
                {
                    break;
                }
            }
        }
    }
}