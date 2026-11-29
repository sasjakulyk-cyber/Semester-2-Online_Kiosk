using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineKiosk_Logic;
using System.ComponentModel.DataAnnotations;

namespace OnlineKiosk_UI.Pages
{
    public class RegistrationModel : PageModel
    {
        private readonly UserService _userService;

        public RegistrationModel(UserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public RegistrationInput Input { get; set; } = new();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                _userService.RegisterUser(Input.Name.Trim(), Input.Email.Trim(), Input.Password);
                TempData["RegistrationMessage"] = "Your account was created. Please sign in.";
                return RedirectToPage("/Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message.Contains("already in use", StringComparison.OrdinalIgnoreCase)
                    ? ex.Message
                    : ex.Message);//"Unable to create your account right now. Please try again.");
                return Page();
            }
        }

        public class RegistrationInput
        {
            [Required, StringLength(100, MinimumLength = 2), Display(Name = "Full name")]
            public string Name { get; set; } = string.Empty;

            [Required, EmailAddress, Display(Name = "Email address")]
            public string Email { get; set; } = string.Empty;

            [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password), Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirm password")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }
    }
}
