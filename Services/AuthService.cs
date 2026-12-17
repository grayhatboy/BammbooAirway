using BamnbooAirways.Data;
using BamnbooAirways.DTOs;
using BamnbooAirways.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BamnbooAirways.Services;

public sealed class AuthService(
    VNAirportDbContext dbContext,
    IPasswordHasher<AirlineUser> passwordHasher,
    IJwtTokenService jwtTokenService) : IAuthService
{

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await dbContext.Users.AnyAsync(x => x.Email == email, cancellationToken))
            throw new DuplicateEmailException();

        var user = new AirlineUser
        {
            FullName = request.FullName.Trim(),
            Email = email,
            Role = UserRole.Customer,
            SkyMiles = 0
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        await dbContext.Users.AddAsync(user, cancellationToken);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new DuplicateEmailException();
        }

        return CreateAuthResponse(user);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await dbContext.Users.SingleOrDefaultAsync(x => x.Email == email, cancellationToken);
        if (user is null)
            return null;

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
            return null;
        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return CreateAuthResponse(user);
    }

    private AuthResponse CreateAuthResponse(AirlineUser user)
    {
        var token = jwtTokenService.CreateToken(user);
        return new AuthResponse(token.AccessToken, "Bearer", token.ExpiresAtUtc,
            new UserResponse(user.Id, user.FullName, user.Email, user.Role, user.SkyMiles));
    }
}
