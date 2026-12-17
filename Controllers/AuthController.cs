using System.ComponentModel.DataAnnotations;
using BamnbooAirways.DTOs;
using BamnbooAirways.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BamnbooAirways.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || request.FullName.Trim().Length > 200)
            return BadRequest("Họ tên là bắt buộc và không được vượt quá 200 ký tự.");
        if (string.IsNullOrWhiteSpace(request.Email) || request.Email.Length > 320 ||
            !new EmailAddressAttribute().IsValid(request.Email))
            return BadRequest("Email không hợp lệ.");
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 12)
            return BadRequest("Mật khẩu phải có ít nhất 12 ký tự.");

        try
        {
            return Ok(await authService.RegisterAsync(request, cancellationToken));
        }
        catch (DuplicateEmailException)
        {
            return Conflict("Email đã được sử dụng.");
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Email và mật khẩu là bắt buộc.");

        var response = await authService.LoginAsync(request, cancellationToken);
        return response is null ? Unauthorized("Email hoặc mật khẩu không đúng.") : Ok(response);
    }
}
