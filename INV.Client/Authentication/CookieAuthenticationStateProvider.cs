using System.Net.Http.Json;
using System.Security.Claims;
using INV.App.Users;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace INV.Client.Authentication;

public class CookieAuthenticationStateProvider(HttpClient httpClient)
    : AuthenticationStateProvider
{
    private static readonly AuthenticationState Anonymous =
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var userResponse = await httpClient.GetFromJsonAsync<UserInfo>("api/Auth/user");

            if (userResponse == null || !userResponse.IsAuthenticated)
                return Anonymous;

            return BuildAuthState(userResponse.UserName!, userResponse.Role!);
        }
        catch
        {
            return Anonymous;
        }
    }

    public async Task<bool> TryRefreshAsync()
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "api/Auth/refresh");
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            var response = await httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public void MarkUserAsAuthenticated(string userName, string role)
    {
        var authState = BuildAuthState(userName, role);
        NotifyAuthenticationStateChanged(Task.FromResult(authState));
    }

    public async Task NotifyUserAuthentication()
    {
        var authState = await GetAuthenticationStateAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(authState));
    }

    public void MarkUserAsLoggedOut()
    {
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