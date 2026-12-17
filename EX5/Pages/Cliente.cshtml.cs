using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static EX5.Pages.CreateReservaModel;

namespace EX5.Pages
{
    public class ClienteModel : PageModel
    {
        public class Cliente
        {
            public int Id { get; set; }
            public string Nome { get; set; }
            public string Email { get; set; }
            public List<Reserva> Reservas { get; set; }
        }

        public void OnGet()
        {
        }
    }
}
