using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface IAuthService
{
    Task<(bool Success, string Message, AuthResponse? Data, IEnumerable<string>? Errors)> RegisterAsync(RegisterRequest request);
    Task<(bool Success, string Message, AuthResponse? Data)> LoginAsync(LoginRequest request);
    Task<(bool Success, string Message)> LogoutAsync();
}
