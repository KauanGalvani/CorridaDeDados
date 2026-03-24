using System.Security.Cryptography;


namespace CorridaDeDados.ConsoleApp
{
    static class Computador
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
            #region Computador
            do
            {

                Cabecalho();

                Console.WriteLine($"\nO computador está na posição {posicao} de {limiteLinhaDeChegada}");

                Console.WriteLine("");

                Console.WriteLine("Precione ENTER para lançar o dado... ");
                Console.ReadLine();
                int resultadoComputador = RandomNumberGenerator.GetInt32(1, 7);

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("------------------------------------------");
                Console.WriteLine($"O numero sorteado foi {resultadoComputador}");
                Console.WriteLine("------------------------------------------");

                posicao += resultadoComputador;

                Console.WriteLine($"\nO computador está na posição {posicao} de {limiteLinhaDeChegada}");
                Console.ResetColor();

                if (posicao == 5 || posicao == 10 || posicao == 15 || posicao == 25)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\nEvento de avanço, o computador avançou {bonusAvanco} casas");
                    Console.ResetColor();
                    posicao += bonusAvanco;
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"\nO computador está na posição {posicao} de {limiteLinhaDeChegada}");
                    Console.ResetColor();
                }

                else if (posicao == 7 || posicao == 13 || posicao == 20)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nEvento!, o computador retornou {recuoPenalidade} casas");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Magenta;
                    posicao -= recuoPenalidade;
                    Console.WriteLine($"\nO computador está na posição {posicao} de {limiteLinhaDeChegada}");
                    Console.ResetColor();
                }

                if (posicao >= limiteLinhaDeChegada)
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("O computador alcançou a linha de chegada");
                    Console.ResetColor();
                    Console.WriteLine("Pressione ENTER para continuar");
                    Console.ReadLine();

                }

                if (resultadoComputador == 6)
                {

                    Console.WriteLine("O computador tirou 6 no dado então ele tera uma rodada extra");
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

        private static void Cabecalho()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("---------------------------");
            Console.WriteLine("Rodada do computador");
            Console.WriteLine("---------------------------");
            Console.ResetColor();
        }
    }
}