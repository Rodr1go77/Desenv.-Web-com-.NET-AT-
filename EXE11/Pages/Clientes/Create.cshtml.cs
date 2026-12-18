using EXE11;
using EXE11.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EXE11.Pages.Clientes;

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

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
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
