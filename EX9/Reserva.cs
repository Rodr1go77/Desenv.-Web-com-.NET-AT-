using static EX9.Pages.CreateClienteModel;
using static EX9.Pages.CreatePacoteTuristicoModel;

namespace EX9
{
    public class Reserva
    {

        public event EventHandler<int>? CapacityReached;

        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico PacoteTuristico { get; set; } = null!;
        public DateTime DataReserva { get; set; }

        public void VerificarCapacidade(int totalReservas, int capacidadeMaxima)
        {
            if (totalReservas > capacidadeMaxima)
            {
                CapacityReached?.Invoke(this, totalReservas);
            }
        }

    }
}