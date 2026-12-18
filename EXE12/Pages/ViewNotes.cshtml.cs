using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EXE12.Pages
{
    [Authorize]
    public class ViewNotesModel : PageModel
    {

        private readonly IWebHostEnvironment _ambiente;

        public ViewNotesModel(IWebHostEnvironment ambiente)
        {
            _ambiente = ambiente;
        }

        [BindProperty]
        public string Texto { get; set; } = string.Empty;

        public List<string> Arquivos { get; set; } = [];
        public string? ConteudoSelecionado { get; set; }

        public void OnGet(string? arquivo)
        {
            string pasta = Path.Combine(_ambiente.WebRootPath, "files");
            Directory.CreateDirectory(pasta);

            Arquivos = Directory.GetFiles(pasta, "*.txt")
                .Select(Path.GetFileName)
                .Where(n => n is not null)
                .Cast<string>()
                .ToList();

            if (!string.IsNullOrWhiteSpace(arquivo))
            {
                string nomeSeguro = Path.GetFileName(arquivo);
                string caminho = Path.Combine(pasta, nomeSeguro);

                if (System.IO.File.Exists(caminho))
                {

                    ConteudoSelecionado = System.IO.File.ReadAllText(caminho);

                }

            }

        }

        public IActionResult OnPost()
        {

            if (!string.IsNullOrWhiteSpace(Texto))
            {

                string pasta = Path.Combine(_ambiente.WebRootPath, "files");
                Directory.CreateDirectory(pasta);

                string nomeArquivo = $"nota-{DateTime.Now:ddMMyyyyHHmmss}.txt";
                string caminho = Path.Combine(pasta, nomeArquivo);

                System.IO.File.WriteAllText(caminho, Texto);


            }

            return RedirectToPage();

        }

    }

}
