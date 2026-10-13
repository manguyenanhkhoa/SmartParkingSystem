using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartParking.Data;
using SmartParking.Models;

namespace SmartParking.Pages;

public class UsersModel : PageModel
{
    public List<Device> Devices => DeviceStore.Devices;
    public List<Notification> Notifications => DeviceStore.Notifications;
    public List<AppUser> Users => UserStore.All;

    public int OnlineCount => Devices.Count(d => d.Status == DeviceStatus.Online);

    public void OnGet()
    {
    }

    public IActionResult OnPostActivate(string email)
    {
        var user = UserStore.All.FirstOrDefault(u => u.Email == email);
        if (user != null)
        {
            user.Active = true;
        }
        return RedirectToPage();
    }
}
