using JobClick.Application.Common.Models;
using JobClick.Application.Features.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobClick.Api.Controllers;

/// <summary>Authentication &amp; account lifecycle (API Contract §4 → Auth).</summary>
public class AuthController : ApiControllerBase
{
    /// <summary>POST /api/v1/auth/login → access + refresh token and the user.</summary>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthSessionDto>>> Login([FromBody] LoginCommand command, CancellationToken ct)
        => Ok(ApiResponse<AuthSessionDto>.Ok(await Mediator.Send(command, ct)));

    /// <summary>POST /api/v1/auth/register → candidate signup.</summary>
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<RegisterResultDto>>> Register([FromBody] RegisterCandidateCommand command, CancellationToken ct)
        => Ok(ApiResponse<RegisterResultDto>.Ok(await Mediator.Send(command, ct)));

    /// <summary>POST /api/v1/auth/register-company → company + admin signup.</summary>
    [HttpPost("register-company")]
    public async Task<ActionResult<ApiResponse<RegisterResultDto>>> RegisterCompany([FromBody] RegisterCompanyCommand command, CancellationToken ct)
        => Ok(ApiResponse<RegisterResultDto>.Ok(await Mediator.Send(command, ct)));

    /// <summary>POST /api/v1/auth/refresh → rotate the refresh token, issue a new session.</summary>
    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthSessionDto>>> Refresh([FromBody] RefreshTokenCommand command, CancellationToken ct)
        => Ok(ApiResponse<AuthSessionDto>.Ok(await Mediator.Send(command, ct)));

    /// <summary>POST /api/v1/auth/logout → revoke the presented refresh token.</summary>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutCommand? command, CancellationToken ct)
    {
        await Mediator.Send(command ?? new LogoutCommand(null), ct);
        return NoContent();
    }

    /// <summary>POST /api/v1/auth/verify-email → confirm the email OTP.</summary>
    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail([FromBody] OtpRequest request, CancellationToken ct)
    {
        await Mediator.Send(new VerifyOtpCommand("email", request.Code, request.Email), ct);
        return NoContent();
    }

    /// <summary>POST /api/v1/auth/verify-phone → confirm the phone OTP.</summary>
    [HttpPost("verify-phone")]
    public async Task<IActionResult> VerifyPhone([FromBody] OtpRequest request, CancellationToken ct)
    {
        await Mediator.Send(new VerifyOtpCommand("phone", request.Code, request.Email), ct);
        return NoContent();
    }

    /// <summary>POST /api/v1/auth/forgot-password → email a reset link (always 204).</summary>
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command, CancellationToken ct)
    {
        await Mediator.Send(command, ct);
        return NoContent();
    }

    /// <summary>POST /api/v1/auth/reset-password → set a new password from a reset token.</summary>
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken ct)
    {
        await Mediator.Send(command, ct);
        return NoContent();
    }

    /// <summary>GET /api/v1/auth/me → the current user, roles, and active company.</summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Me(CancellationToken ct)
        => Ok(ApiResponse<UserDto>.Ok(await Mediator.Send(new GetCurrentUserQuery(), ct)));

    /// <summary>Body for the verify-email / verify-phone endpoints.</summary>
    public record OtpRequest(string Code, string? Email);
}
