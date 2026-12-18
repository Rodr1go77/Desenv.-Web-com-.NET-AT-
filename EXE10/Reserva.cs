using System.ComponentModel.DataAnnotations.Schema;

namespace EXE10
{
    public class Reserva
    {

        public event EventHandler<int>? CapacityReached;

        public int Id { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public PacoteTuristico PacoteTuristico { get; set; } = null!;
        public DateTime DataReserva { get; set; }

        [ForeignKey(nameof(PacoteTuristicoId))]
        public int PacoteTuristicoId { get; set; }

        //RN2
        [ForeignKey(nameof(ClienteId))]
        public int ClienteId { get; set; }

        public Reserva()
        {

        }

        public Reserva(Cliente cliente, PacoteTuristico pacoteTuristico)
        {
            Cliente = cliente;
            PacoteTuristico = pacoteTuristico;
            DataReserva = DateTime.Now;
        }

        public void VerificarCapacidade(int totalReservas, int capacidadeMaxima)
        {
            if (totalReservas > capacidadeMaxima)
            {
                CapacityReached?.Invoke(this, totalReservas);
            }
        }

    }
}