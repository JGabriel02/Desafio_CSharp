//1. Crie um programa com 2 valores do tipo `double` já declaradosque retorne:
// A soma entre esses dois números;
//-A subtração entre os dois números;
//-A multiplicação entre os dois números;
//-A divisão entre os dois números (vale uma verificação se o segundo número é 0!);
//-A média entre os dois números.

namespace DesafioCSharp.Exercicios
{
    public class Exercicio3
    {
        public static void Executar()
        {
            double num1 = 10.5;
            double num2 = 2.5;
            double soma = num1 + num2;
            double subtracao = num1 - num2;
            double multiplicacao = num1 * num2;
            double divisao = num2 != 0 ? num1 / num2 : double.NaN; // Verificação para divisão por zero
            double media = (num1 + num2) / 2;
            Console.WriteLine($"Soma: {soma}");
            Console.WriteLine($"Subtração: {subtracao}");
            Console.WriteLine($"Multiplicação: {multiplicacao}");
            Console.WriteLine($"Divisão: {(num2 != 0 ? divisao.ToString() : "Indefinida (divisão por zero)")}");
            Console.WriteLine($"Média: {media}");
        }


    }
}
