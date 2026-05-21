using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Namespace.Pages.Dashboard
{
    [Authorize]
    public class HomeModel : PageModel
    {
        public void OnGet() { }
    }
}
