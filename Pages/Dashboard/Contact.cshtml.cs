using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Namespace.Pages.Dashboard
{
    [Authorize]
    public class ContactModel : PageModel
    {
        public void OnGet() { }
    }
}
