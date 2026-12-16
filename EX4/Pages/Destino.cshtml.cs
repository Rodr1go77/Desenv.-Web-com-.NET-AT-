using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EX3.Pages
{
    public class DestinoModel : PageModel
    {
        public class Destino
        {
            public int Id { get; set; }
            public string Nome { get; set; }
            public string Pais { get; set; }
        }

        public void OnGet()
        {
        }
    }
}
