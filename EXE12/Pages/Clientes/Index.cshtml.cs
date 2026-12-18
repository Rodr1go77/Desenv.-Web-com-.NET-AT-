using EXE12;
using EXE12.Data;
using EXE12.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EXE12.Pages.Clientes;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ClienteService _clienteService;

    public IndexModel(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    public IList<Cliente> Cliente { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Cliente = await _clienteService.ListarAtivosAsync();
    }
}
