using EXE12;
using EXE12.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EXE12.Pages.Clientes;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly BestTripContext _context;
    public DetailsModel(BestTripContext context)
    {
        _context = context;
    }

    public Cliente Cliente { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes.FirstOrDefaultAsync(m => m.Id == id);
        if (cliente is null)
        {
            return NotFound();
        }
        else
        {
            Cliente = cliente;
        }

        return Page();
    }
}
