using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp.Namespace.Data;
using MyApp.Namespace.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MyApp.Namespace.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _context;

        public RegisterModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; } = "";

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        [BindProperty]
        public string ConfirmPassword { get; set; } = "";

        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public IActionResult OnGet()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToPage("/Dashboard/Home");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validate all fields
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                ErrorMessage = "All fields are required.";
                return Page();
            }

            // Check password match
            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Passwords do not match.";
                return Page();
            }

            // Check password length
            if (Password.Length < 6)
            {
                ErrorMessage = "Password must be at least 6 characters.";
                return Page();
            }

            // Check if email already exists
            var email = Email;
            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                ErrorMessage = "This email is already registered.";
                return Page();
            }

            // Check if username already exists
            var username = Username;
            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                ErrorMessage = "This username is already taken.";
                return Page();
            }

            // Create new user
            var newUser = new User
            {
                Username = Username,
                Email = Email,
                Password = Password, // Note: In production, always hash passwords!
                Roles = "User",
                IsActive = true
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Account created successfully! Please login.";
            return RedirectToPage("/Login");
        }
    }
}
