using EXE12;
using EXE12.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EXE12.Pages.Clientes;

[Authorize]
public class CreateModel : PageModel
{
    private readonly BestTripContext _context;

    public CreateModel(BestTripContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Cliente Cliente { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Clientes.Add(Cliente);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
