using FluentValidation;
using JobClick.Application.Common.Exceptions;
using JobClick.Application.Common.Interfaces;
using JobClick.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace JobClick.Application.Features.Auth;

public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthSessionDto>;

public class RefreshTokenValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenValidator() => RuleFor(x => x.RefreshToken).NotEmpty();
}

public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, AuthSessionDto>
{
    private readonly IAppDbContext _db;
    private readonly IJwtTokenService _jwt;
    private readonly JwtAuth _options;

    public RefreshTokenHandler(IAppDbContext db, IJwtTokenService jwt, IOptions<JwtAuth> options)
    {
        _db = db; _jwt = jwt; _options = options.Value;
    }

    public async Task<AuthSessionDto> Handle(RefreshTokenCommand cmd, CancellationToken ct)
    {
        var hash = _jwt.HashToken(cmd.RefreshToken);
        var token = await _db.RefreshTokens
            .Include(t => t.User).ThenInclude(u => u.UserRoles).ThenInclude(r => r.Role)
            .Include(t => t.User).ThenInclude(u => u.UserRoles).ThenInclude(r => r.Company)
            .FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

        if (token is null || !token.IsActive)
            throw new AuthException("Invalid or expired refresh token.");

        // Rotate: revoke the presented token before issuing a new one.
        token.RevokedAt = DateTime.UtcNow;
        return await AuthSupport.IssueSessionAsync(_db, _jwt, _options, token.User, token.UserAgent, token.IpAddress, ct);
    }
}
