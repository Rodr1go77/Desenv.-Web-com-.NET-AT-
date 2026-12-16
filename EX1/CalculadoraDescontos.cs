namespace EX1
{
    public delegate decimal CalculateDelegate(decimal valor);

    internal class CalculadoraDescontos
    {
        public static decimal Descontar10PorCento (decimal valor)
        {
            return valor * 0.9m;
        }

        public static decimal Acrescer5PorCento(decimal valor)
        {
            return valor * 1.05m;

        }

    }
}

