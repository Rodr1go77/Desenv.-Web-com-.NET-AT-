using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EXE12.Pages
{


    public class ClienteCadastroInput
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "O nome deve ter entre 6 e 50 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "O email não é válido.")]
        public string Email { get; set; } = string.Empty;
    }


    public class CreateClienteModel : PageModel
    {
        [BindProperty]
        public ClienteCadastroInput Cliente { get; set; } = new();

        public string MensagemSucesso { get; set; } = string.Empty;

        public void OnGet()
        {
            Cliente ??= new ClienteCadastroInput();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var nomeLimpo = (Cliente.Nome ?? string.Empty).Trim();
            var emailLimpo = (Cliente.Email ?? string.Empty).Trim();
            MensagemSucesso = $"Cliente '{nomeLimpo}' ({emailLimpo}) cadastrado com sucesso.";

            
            return Page();

        }


    }
}
