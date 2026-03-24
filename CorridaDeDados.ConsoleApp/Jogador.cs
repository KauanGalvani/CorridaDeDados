using System.Security.Cryptography;

namespace CorridaDeDados.ConsoleApp
{


    static class Jogador
    {
        public static int posicao = 0;
        private const int limiteLinhaDeChegada = 30;
        private const int bonusAvanco = 3;
        private const int recuoPenalidade = 2;

        public static bool Venceu()
        {
            return posicao >= limiteLinhaDeChegada;
        }
        public static void ExecutarRodada()
        {
            #region jogador
            do
            {
                ExecutarCabecario();

                Console.WriteLine($"\nVocê está na posição {posicao} de {limiteLinhaDeChegada}");

                Console.WriteLine("");

                Console.WriteLine("Precione ENTER para lançar o dado... ");
                Console.ReadLine();
                int resultado = RandomNumberGenerator.GetInt32(1, 7);

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("------------------------------------------");
                Console.WriteLine($"O numero sorteado foi {resultado}");
                Console.WriteLine("------------------------------------------");

                posicao += resultado;

                Console.WriteLine($"\nVocê está na posição {posicao} de {limiteLinhaDeChegada}");
                Console.ResetColor();


                if (posicao == 5 || posicao == 10 || posicao == 15 || posicao == 25)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\nEvento de avanço, você avançou {bonusAvanco} casas");
                    Console.ResetColor();
                    posicao += bonusAvanco;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\nVocê está na posição {posicao} de {limiteLinhaDeChegada}");
                    Console.ResetColor();

                }

                else if (posicao == 7 || posicao == 13 || posicao == 20)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nEvento!, você retornou {recuoPenalidade} casas");
                    Console.ResetColor();
                    posicao -= recuoPenalidade;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\nVocê está na posição {posicao} de {limiteLinhaDeChegada}");
                    Console.ResetColor();

                }

                if (posicao >= limiteLinhaDeChegada)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("parabens vc alcançou a linha de chegada");
                    Console.ResetColor();

                    Console.WriteLine("Pressione ENTER para continuar");
                    Console.ReadLine();
                    break;
                }

                if (resultado == 6)
                {

                    Console.WriteLine("Você tirou 6 no dado então você tera uma rodada extra;");
                    continue;

                }
                else
                {
                    Console.WriteLine("Pressione ENTER para continuar");
                    Console.ReadLine();

                    Console.Clear();
                    break;
                }
            } while (true);
            #endregion
        }

        private static void ExecutarCabecario()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("---------------------------");
            Console.WriteLine("Rodada do jogador");
            Console.WriteLine("---------------------------");
            Console.ResetColor();

        }
    }

}
