using System.Globalization;

namespace EX1
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            decimal precoDiaria;

            while(true)
            {
                Console.WriteLine("Qual o valor da diária?");
                string? valor = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(valor) && decimal.TryParse(valor, NumberStyles.Number, CultureInfo.CurrentCulture, out precoDiaria))
                {
                    break;
                }

                Console.WriteLine("Valor inválido. Digite um número válido.");

            }

            CalculateDelegate regraDesconto = CalculadoraDescontos.Descontar10PorCento;
            CalculateDelegate regraAcrescimo = CalculadoraDescontos.Acrescer5PorCento;

            decimal precoComDesconto = regraDesconto(precoDiaria);
            decimal precoComAcrescimo = regraAcrescimo(precoDiaria);

            Console.WriteLine($"Valor da diária com desconto: {precoComDesconto:C}");
            Console.WriteLine($"Valor da diária com acréscimo: {precoComAcrescimo:C}");
        }
    }
}


