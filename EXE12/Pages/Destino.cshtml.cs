using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EXE12.Pages
{
    public class DestinoModel : PageModel
    {
        public class Destino
        {
            public int Id { get; set; }
            public string Nome { get; set; } = string.Empty;
            public string Pais { get; set; } = string.Empty;
        }

        public void OnGet()
        {
        }
    }
}
