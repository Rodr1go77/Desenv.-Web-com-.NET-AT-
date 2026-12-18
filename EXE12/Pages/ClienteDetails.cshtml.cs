using EXE12;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace EXE12.Pages
{
    [Authorize]
    public class ClienteDetailsModel : PageModel
    {
        public Cliente? Cliente { get; set; }

        private static readonly List<Cliente> _clientes = new()
        {
            new Cliente { Id = 1, Nome = "Rodrigo Francisco Bisol", Email = "rodrigo@bisol.com", Reservas = new() },
            new Cliente { Id = 2, Nome = "Mariana Costa Almeida", Email = "mariana.almeida@example.com", Reservas = new() },
            new Cliente { Id = 3, Nome = "Gabriel Santos Oliveira", Email = "gabriel.oliveira@example.com", Reservas = new() },
            new Cliente { Id = 4, Nome = "Camila Ferreira Souza", Email = "camila.souza@example.com", Reservas = new() },
            new Cliente { Id = 5, Nome = "Lucas Mendes Ribeiro", Email = "lucas.ribeiro@example.com", Reservas = new() }
        };

        public IActionResult OnGet(int id)
        {
            Cliente = _clientes.FirstOrDefault(c => c.Id == id);

            if (Cliente is null)
                {

                return NotFound();

                }

            return Page();
        }

    }
}
