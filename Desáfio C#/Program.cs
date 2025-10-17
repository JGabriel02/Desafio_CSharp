
using DesafioCSharp.Exercicios;

namespace DesafioCSharp
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== MENU DE DESAFIOS C# ===");
                Console.WriteLine("1 - Mensagem de boas-vindas");
                Console.WriteLine("2 - Nome completo");
                Console.WriteLine("3 - Operações matemáticas");
                Console.WriteLine("4 - Contar caracteres");
                Console.WriteLine("5 - Validador de placa");
                Console.WriteLine("6 - Exibir data em formatos diferentes");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("===========================");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();
                Console.Clear();

                switch (opcao)
                {
                    case "1":
                        Exercicio1.Executar();
                        break;
                    case "2":
                        Exercicio2.Executar();
                        break;
                    case "3":
                        Exercicio3.Executar();
                        break;
                    case "4":
                        Exercicio4.Executar();
                        break;
                    case "5":
                        Exercicio5.Executar();
                        break;
                    case "6":
                        Exercicio6.Executar();
                        break;
                    case "0":
                        Console.WriteLine("Saindo... Até a próxima!");
                        return;
                    default:
                        Console.WriteLine("Opção inválida! Tente novamente.");
                        break;
                }

                Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                Console.ReadKey();
            }
        }
    }
}
