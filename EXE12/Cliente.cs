namespace EXE12
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public DateTime? DeletedAt { get; set; }

        //RN1
        public List<Reserva> Reservas { get; set; } = new();
    }
}
