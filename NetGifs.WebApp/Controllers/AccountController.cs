using Humanizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NetGifs.Application.Enums;
using NetGifs.Application.Models.Account.InputModels;

namespace NetGifs.WebApp.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginInputModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ToastMessage"] = "Oops... some fields are invalid!";
                TempData["ToastType"] = ToastType.Error.Humanize();
                TempData["ToastLabel"] = "Erro";
                
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, false);

            if (!result.Succeeded)
            {
                TempData["ToastMessage"] = "Invalid credentials";
                TempData["ToastType"] = ToastType.Error.Humanize();
                TempData["ToastLabel"] = "Erro";
                
                return View(model);
            }
            
            TempData["ToastLabel"] = "Sucesso";
            TempData["ToastMessage"] = "Welcome to NetGifs!";
            TempData["ToastType"] = ToastType.Success.Humanize();
            return RedirectToAction("Index", "Gifs");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterInputModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ToastMessage"] = "Oops... some fields are invalid!";
                TempData["ToastType"] = ToastType.Error.Humanize();
                TempData["ToastLabel"] = "Erro";
                return View(model);
            }

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError(string.Empty, "Passwords do not match!");;
                return View(model);
            }

            var user = new IdentityUser { Email = model.Email, UserName = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    if (error is { Code: "DuplicateUserName" or "DuplicateEmail" })
                    {
                        ModelState.AddModelError("Email", "Email already registered!");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                TempData["ToastMessage"] = $"Oops... Register failed!";
                TempData["ToastType"] = ToastType.Error.Humanize();
                TempData["ToastLabel"] = "Erro";
                
                return View(model);
            }
            await _signInManager.SignInAsync(user, false);
            TempData["ToastLabel"] = "Sucesso";
            TempData["ToastMessage"] = "Welcome to NetGifs!";
            TempData["ToastType"] = ToastType.Success.Humanize();

            return RedirectToAction("Index", "Gifs");

        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            
            TempData["ToastLabel"] = "Sucesso";
            TempData["ToastMessage"] = "See you soon!";
            TempData["ToastType"] = ToastType.Success.Humanize();
            
            return RedirectToAction("Login", "Account");
        }

    }
}
