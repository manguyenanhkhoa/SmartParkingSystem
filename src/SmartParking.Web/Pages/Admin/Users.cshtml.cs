using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Common;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Admin;

public class UsersModel : AppPageModel
{
    private readonly IAppDbContext _db;
    private readonly AuthService _auth;

    public UsersModel(IAppDbContext db, AuthService auth)
    {
        _db = db;
        _auth = auth;
    }

    public static readonly string[] RoleList = { RoleNames.Admin, RoleNames.Staff, RoleNames.Customer };

    public List<AppUser> Items { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Items = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .OrderBy(u => u.Id)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostSetRoleAsync(int id, string role)
    {
        if (id == CurrentUserId) Flash(Result.Fail("Bạn không thể đổi vai trò của chính mình."));
        else Flash(await _auth.SetRoleAsync(CurrentUserId, id, role));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleActiveAsync(int id, bool active)
    {
        if (id == CurrentUserId) Flash(Result.Fail("Bạn không thể khóa chính mình."));
        else Flash(await _auth.SetActiveAsync(CurrentUserId, id, active));
        return RedirectToPage();
    }
}
