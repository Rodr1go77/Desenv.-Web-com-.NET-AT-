using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static EX3.Pages.DestinoModel;

namespace EX3.Pages
{
    public class PacoteTuristicoModel : PageModel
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
