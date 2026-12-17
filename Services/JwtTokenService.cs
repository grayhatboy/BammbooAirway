using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BamnbooAirways.Entities;
using BamnbooAirways.Helpers;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BamnbooAirways.Services;

public sealed record JwtTokenResult(string AccessToken, DateTime ExpiresAtUtc);

public interface IJwtTokenService
{
    JwtTokenResult CreateToken(AirlineUser user);
}

public sealed class JwtTokenService(IOptions<JwtOptions> jwtOptions) : IJwtTokenService
{
    private readonly JwtOptions _options = jwtOptions.Value;

    public JwtTokenResult CreateToken(AirlineUser user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var role = user.Role switch
        {
            UserRole.Customer => RoleConstants.Customer,
            UserRole.Admin => RoleConstants.Admin,
            _ => throw new ArgumentOutOfRangeException(nameof(user), user.Role, "Unsupported user role.")
        };
        var now = DateTime.UtcNow;
        var expiresAtUtc = now.AddMinutes(_options.AccessTokenMinutes);
        var claims = new[]
        {
            new Claim("UserId", user.Id.ToString()),
            new Claim("Email", user.Email),
            new Claim("Role", role),
            new Claim("SkyMiles", user.SkyMiles.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return new JwtTokenResult(new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
