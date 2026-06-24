using JobClick.Application.Common.Exceptions;
using JobClick.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobClick.Application.Features.Auth;

// ───────────────────────── Current user (/auth/me) ─────────────────────────

public record GetCurrentUserQuery : IRequest<UserDto>;

public class GetCurrentUserHandler : IRequestHandler<GetCurrentUserQuery, UserDto>
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUserContext _current;

    public GetCurrentUserHandler(IAppDbContext db, ICurrentUserContext current)
    {
        _db = db; _current = current;
    }

    public async Task<UserDto> Handle(GetCurrentUserQuery request, CancellationToken ct)
    {
        if (!long.TryParse(_current.GetUserId(), out var userId))
            throw new AuthException("Not authenticated.");

        var user = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(r => r.Role)
            .Include(u => u.UserRoles).ThenInclude(r => r.Company)
            .FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new AuthException("Not authenticated.");

        return AuthSupport.ToUserDto(user);
    }
}

// ───────────────────────── Logout ─────────────────────────

public record LogoutCommand(string? RefreshToken) : IRequest<Unit>;

public class LogoutHandler : IRequestHandler<LogoutCommand, Unit>
{
    private readonly IAppDbContext _db;
    private readonly IJwtTokenService _jwt;

    public LogoutHandler(IAppDbContext db, IJwtTokenService jwt)
    {
        _db = db; _jwt = jwt;
    }

    public async Task<Unit> Handle(LogoutCommand cmd, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(cmd.RefreshToken))
        {
            var hash = _jwt.HashToken(cmd.RefreshToken);
            var token = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
            if (token is not null && token.RevokedAt is null)
            {
                token.RevokedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync(ct);
            }
        }
        return Unit.Value;
    }
}
