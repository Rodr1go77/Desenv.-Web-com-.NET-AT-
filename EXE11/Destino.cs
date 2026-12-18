using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EXE11
{
    public class Destino
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Pais { get; set; } = string.Empty;

        public PacoteTuristico PacoteTuristico { get; set; } = null!;

        //RN1
        [ForeignKey(nameof(PacoteTuristicoId))]
        public int PacoteTuristicoId { get; set; }

    }
}
