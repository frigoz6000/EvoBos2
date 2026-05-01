using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ForecourtEPOS.Client;
using ForecourtEPOS.Client.Auth;
using ForecourtEPOS.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Use the host's base address so the client works on any port
var apiBase = builder.Configuration["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;
var apiBaseUri = new Uri(apiBase);

// AuthService uses its own internal HttpClient for the login call only.
// It exposes CurrentToken, which AuthMessageHandler reads on every outgoing request.
builder.Services.AddSingleton<AuthService>(sp =>
    new AuthService(sp.GetRequiredService<Microsoft.JSInterop.IJSRuntime>(), apiBaseUri));

// Build the shared HttpClient with AuthMessageHandler in the pipeline.
// The handler reads AuthService.CurrentToken on every request — no instance-sharing ambiguity.
builder.Services.AddSingleton(sp =>
{
    var authService = sp.GetRequiredService<AuthService>();
    var handler = new AuthMessageHandler(authService)
    {
        InnerHandler = new HttpClientHandler()
    };
    return new HttpClient(handler) { BaseAddress = apiBaseUri };
});

builder.Services.AddScoped<EposApiService>();

// Blazor auth wiring
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddAuthorizationCore();

var host = builder.Build();

// Restore token from localStorage before first render
var authService = host.Services.GetRequiredService<AuthService>();
await authService.InitializeAsync();

await host.RunAsync();
