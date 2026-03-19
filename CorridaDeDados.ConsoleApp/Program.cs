using System.Security.Cryptography;

namespace CorridaDeDados.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine("Jogo de dados");
                Console.WriteLine("---------------------------");
                Console.WriteLine("");

                Console.WriteLine("Precione ENTER para lançar o dado. ");
                Console.ReadLine();
                int resultado = RandomNumberGenerator.GetInt32(1, 7);

                Console.WriteLine("------------------------------------------");
                Console.WriteLine($"O numero sorteado foi {resultado}");
                Console.WriteLine("------------------------------------------");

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