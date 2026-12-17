using EX4;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EX4.Pages
{
    public class CreateReservaModel : PageModel
    {

        public void OnGet()
        {
            Action<string> registrarNoConsole = mensagem => Console.WriteLine(mensagem);

            var reserva = new Reserva
            {
                Id = 1,
                ClienteId = 1,
                PacoteTuristicoId = 1,
                DataReserva = DateTime.Today
            };

            reserva.CapacityReached += (_, totalReservas) =>
            {
                registrarNoConsole($"[ALERTA] Capacidade do pacote ultrapassada! Total de reservas: {totalReservas} (Reserva #{reserva.Id})");
            };

            int capacidadeMaximaPacote = 3;
            int totalReservasNoPacote = 4; // Maior que a capacidade máxima para disparar o evento

            reserva.VerificarCapacidade(totalReservasNoPacote, capacidadeMaximaPacote);
        }


    }
}
