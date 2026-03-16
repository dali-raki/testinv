using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace INV.Client.Authentication;

public class CookieIncludeHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        request.SetBrowserRequestCredentials(
            BrowserRequestCredentials.Include);
        return base.SendAsync(request, cancellationToken);
    }
}
