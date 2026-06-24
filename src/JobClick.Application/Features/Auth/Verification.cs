using FluentValidation;
using JobClick.Application.Common.Exceptions;
using JobClick.Application.Common.Interfaces;
using JobClick.Domain.Entities;
using JobClick.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace JobClick.Application.Features.Auth;

// ───────────────────────── Verify email / phone OTP ─────────────────────────

/// <summary><c>Channel</c> is the frontend's lowercase 'email' | 'phone'; <c>Email</c> identifies the user pre-login.</summary>
public record VerifyOtpCommand(string Channel, string Code, string? Email) : IRequest<Unit>;

public class VerifyOtpValidator : AbstractValidator<VerifyOtpCommand>
{
    public VerifyOtpValidator()
    {
        RuleFor(x => x.Channel).NotEmpty();
        RuleFor(x => x.Code).NotEmpty();
    }
}

public class VerifyOtpHandler : IRequestHandler<VerifyOtpCommand, Unit>
{
    private readonly IAppDbContext _db;
    private readonly IJwtTokenService _jwt;
    private readonly ICurrentUserContext _current;

    public VerifyOtpHandler(IAppDbContext db, IJwtTokenService jwt, ICurrentUserContext current)
    {
        _db = db; _jwt = jwt; _current = current;
    }

    public async Task<Unit> Handle(VerifyOtpCommand cmd, CancellationToken ct)
    {
        var channel = cmd.Channel.Trim().StartsWith("phone", StringComparison.OrdinalIgnoreCase)
            ? VerificationChannel.Phone
            : VerificationChannel.Email;

        var user = await ResolveUserAsync(cmd.Email, ct)
            ?? throw new NotFoundException("Account could not be resolved for verification.");

        var hash = _jwt.HashToken(cmd.Code.Trim());
        var token = await _db.VerificationTokens
            .Where(t => t.UserId == user.Id && t.Channel == channel && t.ConsumedAt == null)
            .OrderByDescending(t => t.Id)
            .FirstOrDefaultAsync(ct);

        if (token is null || token.CodeHash != hash || token.ExpiresAt < DateTime.UtcNow)
            throw new BusinessRuleException("The verification code is invalid or has expired.");

        token.ConsumedAt = DateTime.UtcNow;
        if (channel == VerificationChannel.Email) user.EmailVerified = true; else user.PhoneVerified = true;
        if (user.Status == UserStatus.PendingVerification) user.Status = UserStatus.Active;

        await _db.SaveChangesAsync(ct);
        return Unit.Value;
    }

    private async Task<User?> ResolveUserAsync(string? email, CancellationToken ct)
    {
        if (long.TryParse(_current.GetUserId(), out var id))
            return await _db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == id, ct);
        if (!string.IsNullOrWhiteSpace(email))
        {
            var normalized = email.Trim().ToLowerInvariant();
            return await _db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Email == normalized, ct);
        }
        return null;
    }
}

// ───────────────────────── Forgot password ─────────────────────────

public record ForgotPasswordCommand(string Email) : IRequest<Unit>;

public class ForgotPasswordValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordValidator() => RuleFor(x => x.Email).NotEmpty().EmailAddress();
}

public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, Unit>
{
    private readonly IAppDbContext _db;
    private readonly IJwtTokenService _jwt;
    private readonly ILogger<ForgotPasswordHandler> _logger;

    public ForgotPasswordHandler(IAppDbContext db, IJwtTokenService jwt, ILogger<ForgotPasswordHandler> logger)
    {
        _db = db; _jwt = jwt; _logger = logger;
    }

    public async Task<Unit> Handle(ForgotPasswordCommand cmd, CancellationToken ct)
    {
        var email = cmd.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        // Always succeed (don't leak whether the email exists).
        if (user is not null)
        {
            var token = AuthSupport.GenerateUrlToken();
            _db.PasswordResetTokens.Add(new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = _jwt.HashToken(token),
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                CreatedAt = DateTime.UtcNow,
            });
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Password reset token for {Email}: {Token}", email, token);
        }
        return Unit.Value;
    }
}

// ───────────────────────── Reset password ─────────────────────────

public record ResetPasswordCommand(string Token, string Password) : IRequest<Unit>;

public class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordValidator()
    {
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(100);
    }
}

public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, Unit>
{
    private readonly IAppDbContext _db;
    private readonly IJwtTokenService _jwt;
    private readonly IPasswordHasher _hasher;

    public ResetPasswordHandler(IAppDbContext db, IJwtTokenService jwt, IPasswordHasher hasher)
    {
        _db = db; _jwt = jwt; _hasher = hasher;
    }

    public async Task<Unit> Handle(ResetPasswordCommand cmd, CancellationToken ct)
    {
        var hash = _jwt.HashToken(cmd.Token.Trim());
        var reset = await _db.PasswordResetTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (reset is null || reset.UsedAt is not null || reset.ExpiresAt < DateTime.UtcNow)
            throw new BusinessRuleException("The reset link is invalid or has expired.");

        var user = await _db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == reset.UserId, ct)
            ?? throw new NotFoundException("User", reset.UserId);

        user.PasswordHash = _hasher.Hash(cmd.Password);
        reset.UsedAt = DateTime.UtcNow;

        // Revoke all active refresh tokens after a password change.
        var active = await _db.RefreshTokens
            .Where(t => t.UserId == user.Id && t.RevokedAt == null)
            .ToListAsync(ct);
        foreach (var t in active) t.RevokedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
