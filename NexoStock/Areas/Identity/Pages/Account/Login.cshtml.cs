#nullable disable

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NexoStock.Models;

namespace NexoStock.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser>
            _administradorInicioSesion;

        private readonly ILogger<LoginModel> _logger;

        public LoginModel(
            SignInManager<ApplicationUser> administradorInicioSesion,
            ILogger<LoginModel> logger)
        {
            _administradorInicioSesion =
                administradorInicioSesion;

            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required(
                ErrorMessage =
                    "El correo electrónico es obligatorio.")]
            [EmailAddress(
                ErrorMessage =
                    "Ingrese un correo electrónico válido.")]
            [Display(
                Name = "Correo electrónico")]
            public string Email { get; set; }

            [Required(
                ErrorMessage =
                    "La contraseña es obligatoria.")]
            [DataType(DataType.Password)]
            [Display(
                Name = "Contraseña")]
            public string Password { get; set; }

            [Display(
                Name = "Recordar mi sesión")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(
            string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(
                    string.Empty,
                    ErrorMessage);
            }

            ReturnUrl = returnUrl
                ?? Url.Content("~/");

            await HttpContext.SignOutAsync(
                IdentityConstants.ExternalScheme);
        }

        public async Task<IActionResult> OnPostAsync(
            string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var resultado =
                await _administradorInicioSesion
                    .PasswordSignInAsync(
                        Input.Email,
                        Input.Password,
                        Input.RememberMe,
                        lockoutOnFailure: false);

            if (resultado.Succeeded)
            {
                _logger.LogInformation(
                    "El usuario inició sesión correctamente.");

                return LocalRedirect(returnUrl);
            }

            if (resultado.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "La cuenta está temporalmente bloqueada.");

                return Page();
            }

            ModelState.AddModelError(
                string.Empty,
                "El correo o la contraseña son incorrectos.");

            return Page();
        }
    }
}