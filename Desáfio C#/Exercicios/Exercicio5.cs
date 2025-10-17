//1.Crie um programa em que o usuário precisa digitar a placa de um veículo e o programa verifica se a placa é válida, seguindo o padrão brasileiro válido até 2018:
//    -A placa deve ter 7 caracteres alfanuméricos;
//-Os três primeiros caracteres são letras (maiúsculas ou minúsculas);
//-Os quatro últimos caracteres são números;

//Ao final, o programa deve exibir ***Verdadeiro*** se a placa for válida e ***Falso*** caso contrário.
namespace DesafioCSharp.Exercicios
{
    public class Exercicio5
    {
        public static void Executar()
        {
            Console.Write("Digite a placa do veículo: ");
            string placa = Console.ReadLine()?.Trim() ?? string.Empty;

            bool placaValida = ValidarPlaca(placa);
            Console.WriteLine(placaValida ? "Verdadeiro" : "Falso");
        }

        static bool ValidarPlaca(string placa)
        {
            if (string.IsNullOrEmpty(placa))
                return false;

            // Remover espaços eventualmente inseridos no meio
            placa = placa.Replace(" ", "");

            if (placa.Length != 7)
                return false;

            // Os três primeiros devem ser letras
            for (int i = 0; i < 3; i++)
            {
                if (!char.IsLetter(placa[i]))
                    return false;
            }

            // Os quatro últimos devem ser dígitos
            for (int i = 3; i < 7; i++)
            {
                if (!char.IsDigit(placa[i]))
                    return false;
            }

            return true;
        }
    }
    }