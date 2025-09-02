using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LoginNaApi2.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Senha { get; set; }

        public string Msg { get; set; }

        public void OnGet()
        {
            Msg = "Olá, faça o seu login:";
        }

        public IActionResult OnPost()
        {
            if (Email == "usuario@exemplo.com" && Senha == "123")
            {
                HttpContext.Session.SetString("email", Email);
                return RedirectToPage("Welcome");
            }
            Msg = "Credenciais inválidas.";
            return Page();
        }
    }
}
