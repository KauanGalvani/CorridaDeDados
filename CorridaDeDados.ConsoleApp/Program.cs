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

            Console.WriteLine("---------------------------");
            Console.WriteLine("Jogo de dados");
            Console.WriteLine("---------------------------");
            Console.WriteLine("");

            while (true)
            {

                int posicaoJogador = 0;
                int posicaoComputador = 0;

                bool JogoEstaEmAndamento = true;
                while (JogoEstaEmAndamento)
                {
                    bool rodadaJogador = true;
                    bool rodadaPc = true;

                    while (rodadaJogador) // loop onde apenas a rodada do jogador esta funcionando
                    {
                        Console.WriteLine($"\nVocê está na posição {posicaoJogador} de {limiteLinhaDeChegada}");

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("---------------------------");
                        Console.WriteLine("Rodada do jogador");
                        Console.WriteLine("---------------------------");
                        Console.ResetColor();

                        Console.WriteLine("");

                        Console.WriteLine("Precione ENTER para lançar o dado... ");
                        Console.ReadLine();
                        int resultado = RandomNumberGenerator.GetInt32(1, 7);

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("------------------------------------------");
                        Console.WriteLine($"O numero sorteado foi {resultado}");
                        Console.WriteLine("------------------------------------------");

                        posicaoJogador += resultado;

                        Console.WriteLine($"\nVocê está na posição {posicaoJogador} de {limiteLinhaDeChegada}");
                        Console.ResetColor();
                        rodadaJogador = false;
                        rodadaPc = true;

                        if (posicaoJogador == 5 || posicaoJogador == 10 || posicaoJogador == 15 || posicaoJogador == 25)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\nEvento de avanço, você avançou {bonusAvanco} casas");
                            Console.ResetColor();
                            posicaoJogador += bonusAvanco;
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"\nVocê está na posição {posicaoJogador} de {limiteLinhaDeChegada}");
                            Console.ResetColor();
                            rodadaJogador = false;
                            rodadaPc = true;
                        }

                        else if (posicaoJogador == 7 || posicaoJogador == 13 || posicaoJogador == 20)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"\nEvento!, você retornou {recuoPenalidade} casas");
                            Console.ResetColor();
                            posicaoJogador -= recuoPenalidade;
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"\nVocê está na posição {posicaoJogador} de {limiteLinhaDeChegada}");
                            Console.ResetColor();
                            rodadaJogador = false;
                            rodadaPc = true;
                        }

                        if (resultado == 6)
                        {
                            rodadaPc = false;
                            Console.WriteLine("Você tirou 6 no dado então você tera uma rodada extra;");
                            continue;

                        }
                        else
                        {
                            rodadaPc = true;
                        }

                        if (posicaoJogador >= limiteLinhaDeChegada)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("parabens vc alcançou a linha de chegada");
                            Console.ResetColor();

                            JogoEstaEmAndamento = false;
                            rodadaJogador = false;
                            rodadaPc = false;
                            Console.WriteLine("Pressione ENter para continuar");
                            Console.ReadLine();
                            continue;
                        }

                        Console.WriteLine("Pressione ENTER para continuar");
                        Console.ReadLine();

                        Console.Clear();
                    }

                    while (rodadaPc)
                    {
                        // turno computador
                        Console.WriteLine($"\nO computador está na posição {posicaoComputador} de {limiteLinhaDeChegada}");

                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("---------------------------");
                        Console.WriteLine("Rodada do computador");
                        Console.WriteLine("---------------------------");
                        Console.ResetColor();

                        Console.WriteLine("");

                        Console.WriteLine("Precione ENTER para lançar o dado... ");
                        Console.ReadLine();
                        int resultadoComputador = RandomNumberGenerator.GetInt32(1, 7);

                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("------------------------------------------");
                        Console.WriteLine($"O numero sorteado foi {resultadoComputador}");
                        Console.WriteLine("------------------------------------------");
                        rodadaJogador = true;
                        rodadaPc = false;

                        posicaoComputador += resultadoComputador;

                        Console.WriteLine($"\nO computador está na posição {posicaoComputador} de {limiteLinhaDeChegada}");
                        Console.ResetColor();

                        if (posicaoComputador == 5 || posicaoComputador == 10 || posicaoComputador == 15 || posicaoComputador == 25)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\nEvento de avanço, o computador avançou {bonusAvanco} casas");
                            Console.ResetColor();
                            posicaoComputador += bonusAvanco;
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            Console.WriteLine($"\nO computador está na posição {posicaoComputador} de {limiteLinhaDeChegada}");
                            Console.ResetColor();
                            rodadaJogador = true;
                            rodadaPc = false;
                        }

                        else if (posicaoComputador == 7 || posicaoComputador == 13 || posicaoComputador == 20)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"\nEvento!, o computador retornou {recuoPenalidade} casas");
                            Console.ResetColor();

                            Console.ForegroundColor = ConsoleColor.Magenta;
                            posicaoComputador -= recuoPenalidade;
                            Console.WriteLine($"\nO computador está na posição {posicaoComputador} de {limiteLinhaDeChegada}");
                            Console.ResetColor();

                            rodadaJogador = true;
                            rodadaPc = false;
                        }

                        if (resultadoComputador == 6)
                        {
                            rodadaJogador = false;
                            rodadaPc = true;
                            Console.WriteLine("O computador tirou 6 no dado então ele tera uma rodada extra");
                            continue;
                        }

                        else
                        {
                            rodadaPc = false;
                            rodadaJogador = true;
                        }

                        if (posicaoComputador >= limiteLinhaDeChegada)
                        {
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            Console.WriteLine("O computador alcançou a linha de chegada");
                            Console.ResetColor();
                            Console.WriteLine("Pressione ENTER para continuar");
                            Console.ReadLine();

                            JogoEstaEmAndamento = false;
                            rodadaJogador = false;
                            rodadaPc = false;
                        }

                        Console.WriteLine("Pressione ENTER para continuar");
                        Console.ReadLine();
                        Console.Clear();

                    }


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