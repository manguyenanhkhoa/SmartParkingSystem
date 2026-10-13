using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartParking.Application.Common;
using SmartParking.Web.Extensions;

namespace SmartParking.Web.Pages;

public abstract class AppPageModel : PageModel
{
    public string? ErrorMessage { get; set; }

    protected int CurrentUserId => User.GetUserId() ?? 0;

    protected bool IsStaff => User.IsStaff();

    protected void Flash(Result result) => TempData[result.Ok ? "Message" : "Error"] = result.Message;

    protected void FlashOk(string message) => TempData["Message"] = message;

    protected void FlashError(string message) => TempData["Error"] = message;
}
