using BamnbooAirways.DTOs;

namespace BamnbooAirways.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}

public sealed class DuplicateEmailException() : Exception("Email đã được sử dụng.");
