namespace EXE10
{
    public class PacoteTuristico
    {
        public int Id { get; set; }
        public string Titulo { get; set; }= string.Empty;
        public decimal Preco { get; set; }

        //RN1
        public List<Destino> Destinos { get; set; } = new();

        //RN3
        public int CapacidadeMaxima { get; set; }
        
        //RN4
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }


    }
}
