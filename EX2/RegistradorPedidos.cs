using System;
using System.Collections.Generic;
using System.Text;

namespace EX2
{
    internal class RegistradorPedidos
    {
        private readonly List<string> _registrosMemoria = [];
        private readonly string _caminhoArquivo;

        public RegistradorPedidos (string caminhoArquivo)
        {
            _caminhoArquivo = caminhoArquivo;
        }

        public IReadOnlyList<string> RegistrosMemoria
        {
            get { return _registrosMemoria; }
        }


        //console
        public void LogToConsole(string mensagem)
        {
            Console.WriteLine($"[Console] {mensagem}");
        }

        //Arquivo
        public void LogToFile(string mensagem)
        {
            using var writer = new StreamWriter(_caminhoArquivo, append: true);
            writer.WriteLine(mensagem);
        }

        //Memória
        public void LogToMemory(string mensagem)
        {
            _registrosMemoria.Add(mensagem);
        }


    }
}
