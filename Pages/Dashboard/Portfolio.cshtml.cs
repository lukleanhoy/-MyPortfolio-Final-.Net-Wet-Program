using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Namespace.Pages.Dashboard
{
    [Authorize]
    public class PortfolioModel : PageModel
    {
        public void OnGet() { }
    }
}
