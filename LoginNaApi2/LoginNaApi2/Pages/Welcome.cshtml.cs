using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LoginNaApi2.Pages
{
    public class WelcomeModel : PageModel
    {
        public string Email { get; set; }

        public void OnGet()
        {
            Email = HttpContext.Session.GetString("email");
        }
    }
}
