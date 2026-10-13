using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Admin;

public class SystemModel : AppPageModel
{
    private readonly IAppDbContext _db;
    private readonly AuditService _audit;

    public SystemModel(IAppDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public List<SystemSetting> Settings { get; private set; } = new();
    public List<AuditLog> Logs { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Settings = await _db.SystemSettings.OrderBy(s => s.Key).AsNoTracking().ToListAsync();
        Logs = await _db.AuditLogs
            .Include(l => l.User)
            .OrderByDescending(l => l.CreatedAt)
            .Take(40)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostSaveAsync(int id, string value)
    {
        var setting = await _db.SystemSettings.FirstOrDefaultAsync(s => s.Id == id);
        if (setting == null)
        {
            FlashError("Không tìm thấy cấu hình.");
            return RedirectToPage();
        }

        setting.Value = (value ?? "").Trim();
        await _db.SaveChangesAsync();
        await _audit.LogAsync(CurrentUserId, "UpdateSetting", $"{setting.Key} = {setting.Value}");
        FlashOk($"Đã lưu cấu hình {setting.Key}.");
        return RedirectToPage();
    }
}
