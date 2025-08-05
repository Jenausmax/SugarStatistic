using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SugarStatistic.Models.Interfaces;
using SugarStatistic.Models.Models;

namespace SugarStatisticWeb.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    [Route("login")]
    public async Task<IActionResult> Login(string username, string password)
    {
        var user = await userService.LoginAsync(username, password, CancellationToken.None);
        
        if(user == null) return Unauthorized();
        
        var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.Email) };
        ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, "Cookies");
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));
        
        return Ok(user.Id);
    }

    [HttpGet]
    [Authorize]
    [Route("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/login");
    }
    
    [HttpPost]
    [Route("register")]
    public async Task<IActionResult> Register(long telegramId, string? username, string? password)
    {
        var userId = await userService.CreateAsync(telegramId, username, password, CancellationToken.None);
        
        return Ok(userId);
    }
}