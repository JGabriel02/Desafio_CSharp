//Crie um programa em que o usuário precisa digitar um nome e uma mensagem de boas vindas personalizada com o nome dele é exibida:  Olá, Welisson! Seja muito bem-vindo!


namespace DesafioCSharp.Exercicios
{
    public class Exercicio1
    {
        public static void Executar()
        {
            Console.Write("Digite seu nome: ");
            string nome = Console.ReadLine();

            Console.WriteLine($"Olá, {nome}! Seja muito bem-vindo!");
        }
    }
}
