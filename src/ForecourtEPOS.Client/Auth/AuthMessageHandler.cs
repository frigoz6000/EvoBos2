using System.Net;
using System.Net.Http.Headers;
using ForecourtEPOS.Client.Services;

namespace ForecourtEPOS.Client.Auth;

/// <summary>
/// Attaches the current JWT Bearer token to every outgoing API request.
/// On 401 responses, clears the stored token so the user is redirected to login.
/// </summary>
public class AuthMessageHandler : DelegatingHandler
{
    private readonly AuthService _authService;

    public AuthMessageHandler(AuthService authService)
    {
        _authService = authService;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _authService.CurrentToken;
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await _authService.LogoutAsync();
        }

        return response;
    }
}
