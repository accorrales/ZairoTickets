using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Zairo.Infrastructure.Auth;

namespace Zairo.Web.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<ZairoUser> _userManager;
        private readonly IEmailSender _emailSender;

        public ForgotPasswordModel(
            UserManager<ZairoUser> userManager,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "El correo es obligatorio.")]
            [EmailAddress(ErrorMessage = "Debe ser un correo válido.")]
            [Display(Name = "Correo electrónico")]
            public string Email { get; set; } = string.Empty;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                // No revelamos si el usuario existe o no
                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            // Token para resetear
            var code = await _userManager.GeneratePasswordResetTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            var callbackUrl = Url.Page(
                "/Account/ResetPassword",
                pageHandler: null,
                values: new { area = "Identity", code, userId = user.Id },
                protocol: Request.Scheme);

            var html = $@"
<p>Hola,</p>
<p>Has solicitado restablecer tu contraseña en <strong>ZAIRO</strong>.</p>
<p>Haz clic en el siguiente enlace para continuar:</p>
<p><a href='{HtmlEncoder.Default.Encode(callbackUrl!)}'>Restablecer contraseña</a></p>
<p>Si no fuiste tú, puedes ignorar este mensaje.</p>";

            await _emailSender.SendEmailAsync(Input.Email, "Restablecer contraseña - ZAIRO", html);

            return RedirectToPage("./ForgotPasswordConfirmation");
        }
    }
}
