using EXE11;
using EXE11.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EXE11.Pages.Clientes;

public class IndexModel : PageModel
{
    private readonly BestTripContext _context;

    public IndexModel(BestTripContext context)
    {
        _context = context;
    }

    public IList<Cliente> Cliente { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Cliente = await _context.Clientes.ToListAsync();
    }
}
