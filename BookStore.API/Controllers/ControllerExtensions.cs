using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers;

public static class ControllerExtensions
{
    // لو الـ claim ناقص بنرمي UnauthorizedAccessException والـ GlobalExceptionHandler بيرجّعها 401
    public static string GetUserId(this ControllerBase controller)
        => controller.User.FindFirstValue(ClaimTypes.NameIdentifier)
           ?? throw new UnauthorizedAccessException("User id claim is missing.");
}
