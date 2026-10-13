using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;
using SmartParking.Web.Extensions;

namespace SmartParking.Web.Pages.Account;

public class ProfileModel : AppPageModel
{
    private readonly AuthService _auth;
    private readonly IAppDbContext _db;

    public ProfileModel(AuthService auth, IAppDbContext db)
    {
        _auth = auth;
        _db = db;
    }

    [BindProperty]
    public string FullName { get; set; } = "";

    [BindProperty]
    public string? Phone { get; set; }

    [BindProperty]
    public string OldPassword { get; set; } = "";

    [BindProperty]
    public string NewPassword { get; set; } = "";

    public AppUser Account { get; private set; } = null!;

    public async Task OnGetAsync()
    {
        await LoadAsync();
        FullName = Account.FullName;
        Phone = Account.Phone;
    }

    public async Task<IActionResult> OnPostUpdateAsync()
    {
        var result = await _auth.UpdateProfileAsync(CurrentUserId, FullName, Phone);
        if (result.Ok)
        {
            await LoadAsync();
            await SignInHelper.SignInAsync(HttpContext, Account);
        }
        Flash(result);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostPasswordAsync()
    {
        Flash(await _auth.ChangePasswordAsync(CurrentUserId, OldPassword, NewPassword));
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        Account = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .AsNoTracking()
            .FirstAsync(u => u.Id == CurrentUserId);
    }
}
