
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using SmartParking.Application.Services;
using SmartParking.Web.Extensions;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Account;

public class LoginModel : AppPageModel
{
    private readonly AuthService _auth;

    public LoginModel(AuthService auth)
    {
        _auth = auth;
    }

    [BindProperty]
    public string Email { get; set; } = "";

    [BindProperty]
    public string Password { get; set; } = "";

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var result = await _auth.ValidateAsync(Email, Password);

        if (!result.Ok)
        {
            ErrorMessage = result.Message;
            return Page();
        }

        var user = result.Value!;

        // Lấy vai trò trực tiếp từ tài khoản vừa xác thực
        var roles = AuthService.RolesOf(user);

        // Tạo Cookie đăng nhập
        await SignInHelper.SignInAsync(HttpContext, user);

        // Customer luôn vào khu vực khách hàng; bỏ qua ReturnUrl trỏ vào trang quản trị.
        if (roles.Contains(RoleNames.Customer))
            return RedirectToPage("/Parking/Map");

        // Admin có Dashboard; Staff bắt đầu tại màn hình vận hành.
        if (roles.Contains(RoleNames.Admin))
        {
            if (!string.IsNullOrWhiteSpace(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                return LocalRedirect(ReturnUrl);

            return RedirectToPage("/Index");
        }

        if (roles.Contains(RoleNames.Staff))
        {
            // Staff chỉ được quay lại các khu vực phục vụ vận hành; không nhận ReturnUrl Dashboard/Admin.
            var staffReturnAllowed = !string.IsNullOrWhiteSpace(ReturnUrl)
                && Url.IsLocalUrl(ReturnUrl)
                && (ReturnUrl.StartsWith("/Staff/Sessions", StringComparison.OrdinalIgnoreCase)
                    || ReturnUrl.StartsWith("/Staff/Devices", StringComparison.OrdinalIgnoreCase)
                    || ReturnUrl.Equals("/Parking/Map", StringComparison.OrdinalIgnoreCase)
                    || ReturnUrl.Equals("/Payments/Index", StringComparison.OrdinalIgnoreCase)
                    || ReturnUrl.StartsWith("/Support/", StringComparison.OrdinalIgnoreCase)
                    || ReturnUrl.Equals("/Account/Profile", StringComparison.OrdinalIgnoreCase));

            if (staffReturnAllowed)
                return LocalRedirect(ReturnUrl!);

            return RedirectToPage("/Staff/Sessions");
        }

        // Tài khoản không có vai trò hợp lệ không được vào khu vực nội bộ.
        await HttpContext.SignOutAsync();
        return RedirectToPage("/Account/AccessDenied");
    }
}
