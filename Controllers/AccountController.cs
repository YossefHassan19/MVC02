using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC02.Entities.Identity;
using MVC02.MailHelpers;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Account;

namespace MVC02.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IMailService mailService;

        public AccountController(UserManager<ApplicationUser> userManager,
                                 SignInManager<ApplicationUser> signInManager,
                                 IMailService mailService)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.mailService = mailService;
        }
        #region Log in

        [HttpGet, AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> LoginAsync(LoginViewModel login)
        {
            if (!ModelState.IsValid) return View(login);

            // Check Email
            var user = await userManager.FindByEmailAsync(login.Email);

            // Check Password
            if (user is not null)
            {
                var result = await signInManager.PasswordSignInAsync(user, login.Password, login.RememberMe, true);
                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");

                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Account Locked , Try again later");
                    return View(login);
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid email or password");
            return View(login);

        }

        #endregion

        #region Logout

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        #endregion

        #region Access Denied

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        #endregion

        #region Forget Password

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);

            if (user is not null)
            {
                // 1- Generate Token
                var token = await userManager.GeneratePasswordResetTokenAsync(user);

                // 2- Generate Link
                var resetLink = Url.Action("ResetPassword", "Account", new {email = model.Email, token = token}, Request.Scheme);
                // Request.Schema => BaseUrl

                // 3- Send Email
                await mailService.SendEmailAsync(new Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = EmailTemplate.ResetPassword(user.FirstName, resetLink)
                });

            }
            return RedirectToAction("CheckYourInbox");
        }
        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (email is null || token is null) return BadRequest();

            return View(new ResetPasswordViewModel() { Email = email, Token = token});
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user is null) return RedirectToAction("Login");

            var result = await userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password changed successfully";
                return RedirectToAction("Login");
            }

            foreach (var err in result.Errors)
            {
                ModelState.AddModelError(string.Empty, err.Description);
            }

            return View(model);
        }

         #endregion
    }
}
