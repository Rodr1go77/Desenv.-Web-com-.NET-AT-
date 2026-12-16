namespace EX2
{
    internal class Program
    {
       private static void Main(string[] args)
        {
            string caminhoLog = Path.Combine(AppContext.BaseDirectory, "pedidos.log");
            var registrador = new RegistradorPedidos(caminhoLog);

            Action<string> registrarOperacao = registrador.LogToConsole;
            registrarOperacao += registrador.LogToFile;
            registrarOperacao += registrador.LogToMemory;


            string mensagemOperacao = ("Reserva registrada com sucesso.");
            registrarOperacao(mensagemOperacao);

            Console.WriteLine($"Total de registros na memória: {registrador.RegistrosMemoria.Count}");
        }
    }
}
