using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DemoMVC.Models;
using DemoMVC.Services;

namespace DemoMVC.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    private readonly IEmailSender _emailSender;
    public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, IEmailSender emailSender)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailSender = emailSender;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new IdentityUser { UserName = model.Email, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
        return View(model);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không chính xác.");
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        if(Request.Headers["X-Requested-With"] == "XMLHttpRequest") {
            return PartialView();
        }
        return View();
    }

    [HttpGet]
    public IActionResult ForgotPassword() => View();
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                // Sinh mã Token reset mật khẩu
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                // Tạo link dẫn về trang ResetPassword kèm Token
                var resetLink = Url.Action("ResetPassword", "Account", new { token = token, email = model.Email }, Request.Scheme);
                // Gửi mail
                await _emailSender.SendEmailAsync(model.Email, "Đặt lại mật khẩu",
                    $"Vui lòng bấm vào liên kết sau để đặt lại mật khẩu: <a href='{resetLink}'>Bấm vào đây</a>");
            }
            
            // Luôn trả về thông báo đã gửi để bảo mật (tránh kẻ xấu dò xem email có tồn tại hay không)
            ViewBag.Message = "Nếu email tồn tại trong hệ thống, liên kết đặt lại mật khẩu đã được gửi đến bạn.";
            return View();
        }
        return View(model);
    }
        [HttpGet]
public IActionResult ResetPassword(string token, string email)
{
    if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
    {
        return RedirectToAction("Login");
    }
    return View(new ResetPasswordViewModel { Token = token, Email = email });
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
{
    if (ModelState.IsValid)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            return RedirectToAction("Login");
        }

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
        if (result.Succeeded)
        {
            return RedirectToAction("Login");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
    return View(model);
}
}