using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace ForecourtEPOS.Client.Services;

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;
    [JsonPropertyName("siteGroupId")]
    public int? SiteGroupId { get; set; }
    [JsonPropertyName("siteId")]
    public int? SiteId { get; set; }
}

public class AuthService
{
    private const string TokenKey = "auth_token";

    private readonly IJSRuntime _js;
    // Dedicated client just for the login call (no auth header needed — endpoint is [AllowAnonymous])
    private readonly HttpClient _loginClient;

    public string? CurrentToken { get; private set; }
    public string? CurrentUsername { get; private set; }
    public string? CurrentRole { get; private set; }

    public event Action? AuthStateChanged;

    public AuthService(IJSRuntime js, Uri apiBaseUri)
    {
        _js = js;
        _loginClient = new HttpClient { BaseAddress = apiBaseUri };
    }

    public async Task InitializeAsync()
    {
        var token = await _js.InvokeAsync<string?>("localStorage.getItem", TokenKey);
        if (!string.IsNullOrEmpty(token))
        {
            CurrentToken = token;
            // Parse claims from the JWT payload so username/role survive page refresh
            ParseJwtClaims(token);
            AuthStateChanged?.Invoke();
        }
    }

    private void ParseJwtClaims(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3) return;

            // Base64Url decode the payload
            var payload = parts[1];
            // Pad to multiple of 4
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            var jsonBytes = Convert.FromBase64String(payload.Replace('-', '+').Replace('_', '/'));
            var json = Encoding.UTF8.GetString(jsonBytes);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Try standard claim names used by .NET JWT
            if (root.TryGetProperty("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", out var nameProp))
                CurrentUsername = nameProp.GetString();

            if (root.TryGetProperty("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", out var roleProp))
                CurrentRole = roleProp.GetString();
        }
        catch
        {
            // If JWT parsing fails, leave username/role null — token may still be valid
        }
    }

    public async Task<(bool Success, string? Error)> LoginAsync(string username, string password)
    {
        try
        {
            var response = await _loginClient.PostAsJsonAsync("api/auth/login", new LoginRequest
            {
                Username = username,
                Password = password
            });

            if (!response.IsSuccessStatusCode)
                return (false, "Invalid username or password.");

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result == null) return (false, "Unexpected server response.");

            await _js.InvokeVoidAsync("localStorage.setItem", TokenKey, result.Token);
            CurrentToken = result.Token;
            CurrentUsername = result.Username;
            CurrentRole = result.Role;

            AuthStateChanged?.Invoke();
            return (true, null);
        }
        catch
        {
            return (false, "Unable to connect to server.");
        }
    }

    public async Task LogoutAsync()
    {
        await _js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        CurrentToken = null;
        CurrentUsername = null;
        CurrentRole = null;
        AuthStateChanged?.Invoke();
    }

    public bool IsAuthenticated => !string.IsNullOrEmpty(CurrentToken);
}
