using EXE12.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EXE12.Pages.Clientes;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly ClienteService _clienteService;

    public DeleteModel(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [BindProperty]
    public Cliente Cliente { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var clientes = await _clienteService.ListarAtivosAsync();
        var cliente = clientes.FirstOrDefault(m => m.Id == id);
        if (cliente is null)
        {
            return NotFound();
        }

        Cliente = cliente;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        await _clienteService.MarcarExcluidoAsync(id.Value);
        return RedirectToPage("./Index");
    }
}