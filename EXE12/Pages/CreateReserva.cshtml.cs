using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EXE12.Pages
{
    [Authorize]
    public class CreateReservaModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "O campo observações é obrigatório.")]
        [MinLength(3, ErrorMessage = "Informe pelo menos 3 caracteres.")]
        public string Observacoes { get; set; } = string.Empty;

        [BindProperty]
        [Range(0, 3, ErrorMessage = "Informe uma quantidade entre 0 e 3.")]
        public int QtdPets { get; set; }

        public string Mensagem { get; set; } = string.Empty;

        public void OnGet()
        {
         }

        public IActionResult OnPost()

        {
            if(!ModelState.IsValid)
            {
                return Page();
            }

            var observacoesLimpas = (Observacoes ?? string.Empty).Trim();
            Mensagem = $"Reserva criada com sucesso! Observações: {observacoesLimpas}, Quantidade de Pets: {QtdPets}";

            return Page();
        }


    }
}
