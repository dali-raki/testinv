using INV.App.Users;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using System.Security.Claims;

namespace INV.Client.Authentication;

public class CookieAuthenticationStateProvider(HttpClient httpClient)
    : AuthenticationStateProvider
{
    private static readonly AuthenticationState Anonymous =
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    private bool _isAuthenticated = false;

    private record CheckResponse(bool HasRefresh);

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_isAuthenticated)
            return Anonymous;

        try
        {
            var checkResponse = await httpClient.GetAsync("api/Auth/check");
            if (!checkResponse.IsSuccessStatusCode)
            {
                _isAuthenticated = false;
                return Anonymous;
            }

            var checkResult = await checkResponse.Content
                .ReadFromJsonAsync<CheckResponse>();

            if (checkResult == null || !checkResult.HasRefresh)
            {
                _isAuthenticated = false;
                return Anonymous;
            }

            var response = await httpClient.GetAsync("api/Auth/user");
            if (!response.IsSuccessStatusCode)
            {
                _isAuthenticated = false;
                return Anonymous;
            }

            var userResponse = await response.Content.ReadFromJsonAsync<object>();

            return BuildAuthState("", "");
        }
        catch
        {
            _isAuthenticated = false;
            return Anonymous;
        }
    }

    public void MarkUserAsAuthenticated(string userName, string role)
    {
        _isAuthenticated = true;
        NotifyAuthenticationStateChanged(
            Task.FromResult(BuildAuthState(userName, role)));
    }

    public async Task NotifyUserAuthentication()
    {
        _isAuthenticated = true;
        var authState = await GetAuthenticationStateAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(authState));
    }

    public void MarkUserAsLoggedOut()
    {
        _isAuthenticated = false;
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
    }

    private static AuthenticationState BuildAuthState(string userName, string role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, userName),
            new(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(claims, "Cookie");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }
}
