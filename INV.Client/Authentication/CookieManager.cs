using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using System.Net;
using System.Net.Http.Json;
using System.Runtime.InteropServices;

namespace INV.Client.Authentication;

public class CookieManager(
    IServiceProvider serviceProvider,
    IHttpClientFactory httpClientFactory) : DelegatingHandler
{
    private static readonly SemaphoreSlim RefreshLock = new(1, 1);

    private record CheckResponse(bool HasRefresh);

    private async Task<bool> HasRefreshTokenAsync(CancellationToken cancellationToken)
    {
        try
        {
            var client = httpClientFactory.CreateClient("RefreshClient");
            var request = new HttpRequestMessage(HttpMethod.Get, "api/Auth/check");
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
            var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode) return false;
            var result = await response.Content
                .ReadFromJsonAsync<CheckResponse>(cancellationToken);
            return result?.HasRefresh ?? false;
        }
        catch
        {
            return false;
        }
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Content != null)
            await request.Content.LoadIntoBufferAsync();

        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        var response = await base.SendAsync(request, cancellationToken);

        bool isRefreshEndpoint = request.RequestUri?.AbsolutePath
            .Contains("api/Auth/refresh", StringComparison.OrdinalIgnoreCase) == true;
        bool isCheckEndpoint = request.RequestUri?.AbsolutePath
            .Contains("api/Auth/check", StringComparison.OrdinalIgnoreCase) == true;
        bool isLoginEndpoint = request.RequestUri?.AbsolutePath
            .Contains("api/Auth/login", StringComparison.OrdinalIgnoreCase) == true;

        bool isBrowser = RuntimeInformation.IsOSPlatform(OSPlatform.Create("BROWSER"));

        if (isBrowser
            && response.StatusCode == HttpStatusCode.Unauthorized
            && !isRefreshEndpoint
            && !isCheckEndpoint
            && !isLoginEndpoint)
        {
            bool hasRefresh = await HasRefreshTokenAsync(cancellationToken);
            if (!hasRefresh)
            {
                var ap = serviceProvider.GetService<AuthenticationStateProvider>()
                    as CookieAuthenticationStateProvider;
                ap?.MarkUserAsLoggedOut();
                return response;
            }

            await RefreshLock.WaitAsync(cancellationToken);
            try
            {
                var refreshClient = httpClientFactory.CreateClient("RefreshClient");
                var refreshRequest = new HttpRequestMessage(
                    HttpMethod.Post, "api/Auth/refresh");
                refreshRequest.SetBrowserRequestCredentials(
                    BrowserRequestCredentials.Include);

                var refreshResponse = await refreshClient
                    .SendAsync(refreshRequest, cancellationToken);

                var authProvider = serviceProvider
                    .GetService<AuthenticationStateProvider>()
                    as CookieAuthenticationStateProvider;

                if (!refreshResponse.IsSuccessStatusCode)
                {
                    authProvider?.MarkUserAsLoggedOut();
                    return response;
                }

                if (authProvider != null)
                    await authProvider.NotifyUserAuthentication();

                response.Dispose();

                var retryRequest = new HttpRequestMessage(
                    request.Method, request.RequestUri);

                foreach (var header in request.Headers)
                    retryRequest.Headers
                        .TryAddWithoutValidation(header.Key, header.Value);

                if (request.Content != null)
                {
                    var buffer = await request.Content
                        .ReadAsByteArrayAsync(cancellationToken);
                    retryRequest.Content = new ByteArrayContent(buffer);
                    foreach (var header in request.Content.Headers)
                        retryRequest.Content.Headers
                            .TryAddWithoutValidation(header.Key, header.Value);
                }

                retryRequest.SetBrowserRequestCredentials(
                    BrowserRequestCredentials.Include);

                return await base.SendAsync(retryRequest, CancellationToken.None);
            }
            finally
            {
                RefreshLock.Release();
            }
        }

        return response;
    }
}