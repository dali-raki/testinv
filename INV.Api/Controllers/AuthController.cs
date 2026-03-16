using INV.Api.Services;
using INV.App.Users;
using INV.Domain.Tokens;
using INV.Domain.Users;
using INV.Repositorie.Tokens;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace INV.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    ITokenService tokenService,
    ITokenStorage tokenStorage) : ControllerBase
{

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(UserRequest request)
    {
        try
        {
            var user = new User
            {
                Id = Guid.Parse("7446EF1A-3755-444D-AD19-E04E045CE176"),
                Email = "red@gmail.com"
            };

            var AccessToken = tokenService.GenerateAccessToken(user);
            var RefreshToken = tokenService.GenerateRefreshToken();

            setAuthCookies(AccessToken, RefreshToken);

            var tokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = RefreshToken,
                ExpiryDate = DateTime.Now.AddMinutes(30),
                IsRevoked = false,
                CreatedAt = DateTime.Now
            };
            var insertedRow = await tokenStorage.InsertRefreshToken(tokenEntity);

            return insertedRow == 0
                ? BadRequest()
                : Ok(new UserResponse
                {
                    Token = AccessToken,
                    RefreshToken = RefreshToken,
                    Message = "Login successfully"
                });

        }
        catch (Exception ex)
        {
            return Problem(ex.Message);
        }
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken()
    {
        var refreshToken = Request.Cookies["refresh_token"];

        if (string.IsNullOrEmpty(refreshToken))
            return Unauthorized();
        var existing = await tokenStorage.SelectRefreshTokenByToken(refreshToken);

        if (existing is null || existing.IsRevoked || existing.ExpiryDate < DateTime.Now)
            return Unauthorized();

        /*var user = await userStorage.GetUserById(existing.UserId);
        if (user == null)
            return Unauthorized();*/
        var user = new User
        {
            Id = Guid.Parse("7446EF1A-3755-444D-AD19-E04E045CE176"),
            Email = "red@gmail.com"
        };
        var AccessToken = tokenService.GenerateAccessToken(user);
        var RefreshToken = tokenService.GenerateRefreshToken();
        setAuthCookies(AccessToken, RefreshToken);

        existing.IsRevoked = true;
        existing.ReplacedByToken = RefreshToken;
        await tokenStorage.UpdateRefreshToken(existing);

        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = RefreshToken,
            ExpiryDate = DateTime.Now.AddMinutes(30),
            IsRevoked = false,
            CreatedAt = DateTime.Now
        };
        await tokenStorage.InsertRefreshToken(newRefreshToken);

        return Ok(new UserResponse
        {
            Token = AccessToken,
            RefreshToken = RefreshToken,
            Message = "Create "
        });
    }
  
    [HttpGet("user"), Authorize]
    public IActionResult GetCurrentUser()
    {
        if (!User.Identity!.IsAuthenticated)
            return Ok(new { IsAuthenticated = false });

        var userName = User.Identity.Name ?? string.Empty;
        var role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value ?? string.Empty;

        return Ok(new 
        {
            IsAuthenticated = true,
            UserName = userName,
            Role = role
        });
    }
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        Response.Cookies.Delete("access_token");
        Response.Cookies.Delete("refresh_token");
        return Ok();
    }

    [HttpGet("check")]
    public IActionResult Check()
    {
        bool hasRefresh = Request.Cookies.ContainsKey("refresh_token");
        return Ok(new { hasRefresh });
    }

    private void setAuthCookies(string accessToken, string refreshToken)
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.Now.AddMinutes(1)
        };

        Response.Cookies.Append("access_token", accessToken, options);
        Response.Cookies.Append("refresh_token", refreshToken, options);
    }
}