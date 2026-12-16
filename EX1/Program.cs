using System.Globalization;

namespace EX1
{
    internal class Program
    {
        private static void Main(string[] args)
        {



            Console.WriteLine("Qual o valor da diária?");
            decimal valor = decimal.TryParse(Console.ReadLine());

            CalculateDelegate regraDesconto = CalculadoraDescontos.Descontar10PorCento;

            decimal precoComDesconto = regraDesconto(valor);

            Console.WriteLine($"Valor da diária com desconto: {precoComDesconto:C}");
        }
    }
}


