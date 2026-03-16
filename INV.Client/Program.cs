using INV.Client;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using INV.Client.Authentication;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddTransient<CookieIncludeHandler>();
builder.Services.AddTransient<CookieManager>();

builder.Services.AddHttpClient("PlainClient", client =>
    client.BaseAddress = new Uri("http://localhost:5000/"))
    .AddHttpMessageHandler<CookieIncludeHandler>();

builder.Services.AddHttpClient("RefreshClient", client =>
    client.BaseAddress = new Uri("http://localhost:5000/"))
    .AddHttpMessageHandler<CookieIncludeHandler>();

builder.Services.AddHttpClient("MainClient", client =>
    client.BaseAddress = new Uri("http://localhost:5000/"))
    .AddHttpMessageHandler<CookieManager>();

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>()
      .CreateClient("MainClient"));
builder.Services.AddScoped<CookieAuthenticationStateProvider>();

builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<CookieAuthenticationStateProvider>());

await builder.Build().RunAsync();
