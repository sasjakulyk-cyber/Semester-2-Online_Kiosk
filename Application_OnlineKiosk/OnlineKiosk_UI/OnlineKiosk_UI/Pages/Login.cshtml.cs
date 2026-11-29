using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineKiosk_Logic;
using OnlineKiosk_UI.Extensions;
using System.ComponentModel.DataAnnotations;

namespace OnlineKiosk_UI.Pages
{
    public class LoginModel : PageModel
    {
        private readonly UserService _userService;

        public LoginModel(UserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public LoginInput Input { get; set; } = new();

        public void OnGet()
        {
            if (TempData.TryGetValue("RegistrationMessage", out var message))
            {
                ViewData["RegistrationMessage"] = message?.ToString();
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                var user = _userService.Login(Input.Email.Trim(), Input.Password);
                HttpContext.Session.SetObject("LoggedInUser", user);
                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message == "Invalid email or password."
                    ? ex.Message
                    : ex.Message);//"Unable to sign in right now. Please try again.");
                return Page();
            }
        }

        public class LoginInput
        {
            [Required, EmailAddress, Display(Name = "Email address")]
            public string Email { get; set; } = string.Empty;

            [Required, DataType(DataType.Password), Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;
        }
    }
}
