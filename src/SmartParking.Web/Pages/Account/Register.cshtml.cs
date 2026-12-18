using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.Services;
using SmartParking.Web.Extensions;

namespace SmartParking.Web.Pages.Account;

public class RegisterModel : AppPageModel
{
    private readonly AuthService _auth;

    public RegisterModel(AuthService auth)
    {
        _auth = auth;
    }

    [BindProperty]
    public string FullName { get; set; } = "";

    [BindProperty]
    public string Email { get; set; } = "";

    [BindProperty]
    public string? Phone { get; set; }

    [BindProperty]
    public string Password { get; set; } = "";

    [BindProperty]
    public string ConfirmPassword { get; set; } = "";

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Mật khẩu nhập lại không khớp.";
            return Page();
        }

        var result = await _auth.RegisterAsync(FullName, Email, Password, Phone);
        if (!result.Ok)
        {
            ErrorMessage = result.Message;
            return Page();
        }

        //await SignInHelper.SignInAsync(HttpContext, result.Value!);
        //return RedirectToPage("/Index");
        TempData["SuccessMessage"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";
        return RedirectToPage("/Account/Login");
    }
}
