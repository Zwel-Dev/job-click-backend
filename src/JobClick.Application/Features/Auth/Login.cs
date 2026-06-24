using FluentValidation;
using JobClick.Application.Common.Exceptions;
using JobClick.Application.Common.Interfaces;
using JobClick.Domain.Enums;
using JobClick.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace JobClick.Application.Features.Auth;

public record LoginCommand(string Email, string Password, bool RememberMe) : IRequest<AuthSessionDto>;

public class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginHandler : IRequestHandler<LoginCommand, AuthSessionDto>
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;
    private readonly JwtAuth _options;

    public LoginHandler(IAppDbContext db, IPasswordHasher hasher, IJwtTokenService jwt, IOptions<JwtAuth> options)
    {
        _db = db; _hasher = hasher; _jwt = jwt; _options = options.Value;
    }

    public async Task<AuthSessionDto> Handle(LoginCommand cmd, CancellationToken ct)
    {
        var email = cmd.Email.Trim().ToLowerInvariant();
        var user = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(r => r.Role)
            .Include(u => u.UserRoles).ThenInclude(r => r.Company)
            .FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user is null || !_hasher.Verify(cmd.Password, user.PasswordHash))
            throw new AuthException("Invalid email or password.");

        if (user.Status is UserStatus.Suspended or UserStatus.Inactive)
            throw new AuthException("This account is not active. Contact support.");

        user.LastLoginAt = DateTime.UtcNow;
        return await AuthSupport.IssueSessionAsync(_db, _jwt, _options, user, null, null, ct);
    }
}
