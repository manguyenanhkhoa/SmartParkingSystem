using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.Common;

namespace SmartParking.Web.Extensions;

public static class ApiExtensions
{
    public static IActionResult ToResponse(this ControllerBase controller, Result result)
        => result.Ok
            ? controller.Ok(new { message = result.Message })
            : controller.BadRequest(new { error = result.Message });
}
