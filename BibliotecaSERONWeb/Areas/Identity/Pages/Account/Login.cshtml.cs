using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BibliotecaSERONWeb.Areas.Identity.Pages.Account
{
 public class LoginModel : PageModel
 {
 private readonly SignInManager<IdentityUser> _signInManager;
 private readonly UserManager<IdentityUser> _userManager;

 public LoginModel(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
 {
 _signInManager = signInManager;
 _userManager = userManager;
 }

 [BindProperty]
 public InputModel Input { get; set; } = new InputModel();

 public string ReturnUrl { get; set; }

 public IList<AuthenticationScheme> ExternalLogins { get; set; } = new List<AuthenticationScheme>();

 public class InputModel
 {
 [Required(ErrorMessage = "El correo es obligatorio.")]
 [EmailAddress(ErrorMessage = "Correo inválido.")]
 public string Email { get; set; } = string.Empty;

 [Required(ErrorMessage = "La contraseña es obligatoria.")]
 [DataType(DataType.Password)]
 public string Password { get; set; } = string.Empty;

 public bool RememberMe { get; set; }
 }

 public async Task OnGetAsync(string returnUrl = null)
 {
 ReturnUrl = returnUrl ?? Url.Content("~/");
 ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
 }

 public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
 {
 ReturnUrl = returnUrl ?? Url.Content("~/");
 if (!ModelState.IsValid) return Page();
 var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
 if (result.Succeeded)
 {
 return LocalRedirect(ReturnUrl);
 }
 ModelState.AddModelError(string.Empty, "Inicio de sesión inválido.");
 return Page();
 }
 }
}