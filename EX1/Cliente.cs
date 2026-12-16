using System;
using System.Collections.Generic;
using System.Text;

namespace EX1
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public List<Reserva> Reservas { get; set; }
    }

}