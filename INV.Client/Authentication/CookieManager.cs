using Microsoft.AspNetCore.Components.WebAssembly.Http;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net;

namespace INV.Client.Authentication;

public class CookieManager(
    IServiceProvider serviceProvider,
    IHttpClientFactory httpClientFactory) : DelegatingHandler  
{
    private static readonly SemaphoreSlim RefreshLock = new(1, 1);

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Content != null)
            await request.Content.LoadIntoBufferAsync();

        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        var response = await base.SendAsync(request, cancellationToken);

        bool isRefreshEndpoint = request.RequestUri?.AbsolutePath
            .Contains("api/Auth/refresh", StringComparison.OrdinalIgnoreCase) == true;

        if (response.StatusCode == HttpStatusCode.Unauthorized && !isRefreshEndpoint)
        {
            await RefreshLock.WaitAsync(cancellationToken);
            try
            {
                var refreshClient = httpClientFactory.CreateClient("RefreshClient");

                var refreshRequest = new HttpRequestMessage(
                    HttpMethod.Post, "api/Auth/refresh");
                refreshRequest.SetBrowserRequestCredentials(
                    BrowserRequestCredentials.Include);

                var refreshResponse = await refreshClient.SendAsync(
                    refreshRequest, cancellationToken);

                if (refreshResponse.IsSuccessStatusCode)
                {
                    if (serviceProvider.GetService<AuthenticationStateProvider>()
                        is CookieAuthenticationStateProvider authProvider)
                        await authProvider.NotifyUserAuthentication();

                    response.Dispose();
                    var retryRequest = await CloneRequest(request);
                    retryRequest.SetBrowserRequestCredentials(
                        BrowserRequestCredentials.Include);
                    return await base.SendAsync(retryRequest, cancellationToken);
                }
                else
                {
                    if (serviceProvider.GetService<AuthenticationStateProvider>()
                        is CookieAuthenticationStateProvider authProvider)
                        authProvider.MarkUserAsLoggedOut();
                }
            }
            finally
            {
                RefreshLock.Release();
            }
        }

        return response;
    }

    private static async Task<HttpRequestMessage> CloneRequest(HttpRequestMessage request)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri);

        foreach (var header in request.Headers)
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

        if (request.Content != null)
        {
            var ms = new MemoryStream();
            await request.Content.CopyToAsync(ms);
            ms.Position = 0;
            clone.Content = new StreamContent(ms);
            foreach (var header in request.Content.Headers)
                clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        return clone;
    }
}