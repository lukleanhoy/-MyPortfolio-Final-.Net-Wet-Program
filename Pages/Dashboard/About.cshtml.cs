using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Namespace.Pages.Dashboard
{
    [Authorize]
    public class AboutModel : PageModel
    {
        public void OnGet() { }
    }
}
