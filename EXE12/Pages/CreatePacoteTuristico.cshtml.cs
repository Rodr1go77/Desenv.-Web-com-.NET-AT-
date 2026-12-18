using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EXE12.Pages
{
    [Authorize]
    public class CreatePacoteTuristicoModel : PageModel
    {

        [BindProperty]
        [Required (ErrorMessage = "O nome do pacote turístico é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome do pacote turístico deve ter pelo menos 3 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        public string MensagemSucesso { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var nomeLimpo = (Nome ?? string.Empty).Trim();
            MensagemSucesso = $"Pacote '{nomeLimpo}' cadastrado com sucesso.";

            return Page();

        }

    }
}
