using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static EX4.Pages.DestinoModel;

namespace EX4.Pages
{
    public class CreatePacoteTuristicoModel : PageModel
    {
        public class PacoteTuristico
        {
            public int Id { get; set; }
            public string Titulo { get; set; }
            public DateTime DataInicio { get; set; }
            public int CapacidadeMaxima { get; set; }
            public decimal Preco { get; set; }
            public List<Destino> Destinos { get; set; }
        }


        public void OnGet()
        {
        }
    }
}
