//Crie um programa que concatene um nome e um sobrenome
//inseridos pelo usuário e ao final exiba o nome completo.

namespace DesafioCSharp.Exercicios
{
    public class Exercicio2
    {
        public static void Executar()
        {
            Console.Write("Digite seu nome: ");
            string nome = Console.ReadLine();

            Console.Write("Digite seu sobrenome: ");
            string sobrenome = Console.ReadLine();

            Console.WriteLine($"Seu nome completo é: {nome} {sobrenome}");
        }
    }
}

