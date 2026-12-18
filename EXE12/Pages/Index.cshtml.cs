using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace EXE12.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty] 
        public string Usuario { get; set; } = string.Empty;
        
        [BindProperty]
        public string Senha { get; set; } = string.Empty;

        public void OnGet()
        {

        }

        public async Task<IActionResult> OnPostAsync()
        {
            if(Usuario != "admin" || Senha != "123")
            {
                ModelState.AddModelError(string.Empty, "Usuário ou senha inválidos.");
                return Page();
            }

            var claims = new List<Claim> { new(ClaimTypes.Name, Usuario) };
            var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidade));


            return RedirectToPage("/Index");
        }



    }
}
