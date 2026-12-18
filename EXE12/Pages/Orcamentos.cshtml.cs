using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EXE12.Pages
{
    [Authorize]
    public class OrcamentosModel : PageModel
    {
        [BindProperty]
        public int Duracao { get; set; }

        [BindProperty]
        public int ValorDiaria { get; set; }

        public decimal? TotalCalculado { get; private set; }

        // OnGet: prepara a exibição inicial da página
        public void OnGet()
        {
        }
        // OnPost: valida as entradas e calcula o valor total usando Func<int, int, decimal> com lambda
        public void OnPost()
        {
            if (Duracao <= 0 || ValorDiaria <= 0)
            {
                ModelState.AddModelError(string.Empty, "Informe valores maiores do que zero");
                return;
            }

            Func<int, int, decimal> calcularTotal = (qtd, diaria) => qtd * (decimal)diaria;
            TotalCalculado = calcularTotal(Duracao, ValorDiaria);

        }


    }
}
