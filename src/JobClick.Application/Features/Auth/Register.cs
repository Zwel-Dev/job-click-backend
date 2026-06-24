using FluentValidation;
using JobClick.Application.Common.Exceptions;
using JobClick.Application.Common.Interfaces;
using JobClick.Domain.Entities;
using JobClick.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace JobClick.Application.Features.Auth;

// ───────────────────────── Candidate registration ─────────────────────────

public record RegisterCandidateCommand(
    string FullName, string Email, string Phone, string Password, bool AcceptTerms)
    : IRequest<RegisterResultDto>;

public class RegisterCandidateValidator : AbstractValidator<RegisterCandidateCommand>
{
    public RegisterCandidateValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(100);
        RuleFor(x => x.AcceptTerms).Equal(true).WithMessage("You must accept the terms.");
    }
}

public class RegisterCandidateHandler : IRequestHandler<RegisterCandidateCommand, RegisterResultDto>
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;
    private readonly ILogger<RegisterCandidateHandler> _logger;

    public RegisterCandidateHandler(IAppDbContext db, IPasswordHasher hasher, IJwtTokenService jwt,
        ILogger<RegisterCandidateHandler> logger)
    {
        _db = db; _hasher = hasher; _jwt = jwt; _logger = logger;
    }

    public async Task<RegisterResultDto> Handle(RegisterCandidateCommand cmd, CancellationToken ct)
    {
        var email = cmd.Email.Trim().ToLowerInvariant();
        if (await _db.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == email, ct))
            throw new ConflictException("An account with this email already exists.");

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Code == RoleCode.Candidate, ct)
            ?? throw new BusinessRuleException("Candidate role is not configured. Seed roles first.");

        var user = new User
        {
            Email = email,
            FullName = cmd.FullName.Trim(),
            Phone = cmd.Phone.Trim(),
            PasswordHash = _hasher.Hash(cmd.Password),
            Status = UserStatus.PendingVerification,
        };
        user.UserRoles.Add(new UserRole { Role = role, CreatedAt = DateTime.UtcNow });

        var otp = AuthSupport.GenerateOtp();
        _db.Users.Add(user);
        _db.VerificationTokens.Add(new VerificationToken
        {
            User = user,
            Channel = VerificationChannel.Email,
            CodeHash = _jwt.HashToken(otp),
            ExpiresAt = DateTime.UtcNow.AddMinutes(30),
            CreatedAt = DateTime.UtcNow,
        });
        await _db.SaveChangesAsync(ct);

        // Email delivery is out of scope for the MVP slice — log the OTP for dev.
        _logger.LogInformation("Email OTP for {Email}: {Otp}", email, otp);

        return new RegisterResultDto { UserId = user.Id, Email = email, RequiresVerification = true };
    }
}

// ───────────────────────── Company registration ─────────────────────────

public record RegisterCompanyCommand(
    string CompanyName, string Industry, string CompanySize,
    string AdminFullName, string WorkEmail, string Phone, string Password, bool AcceptTerms)
    : IRequest<RegisterResultDto>;

public class RegisterCompanyValidator : AbstractValidator<RegisterCompanyCommand>
{
    public RegisterCompanyValidator()
    {
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AdminFullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.WorkEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(100);
        RuleFor(x => x.AcceptTerms).Equal(true).WithMessage("You must accept the terms.");
    }
}

public class RegisterCompanyHandler : IRequestHandler<RegisterCompanyCommand, RegisterResultDto>
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;
    private readonly ILogger<RegisterCompanyHandler> _logger;

    public RegisterCompanyHandler(IAppDbContext db, IPasswordHasher hasher, IJwtTokenService jwt,
        ILogger<RegisterCompanyHandler> logger)
    {
        _db = db; _hasher = hasher; _jwt = jwt; _logger = logger;
    }

    public async Task<RegisterResultDto> Handle(RegisterCompanyCommand cmd, CancellationToken ct)
    {
        var email = cmd.WorkEmail.Trim().ToLowerInvariant();
        if (await _db.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == email, ct))
            throw new ConflictException("An account with this email already exists.");

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Code == RoleCode.CompanyAdmin, ct)
            ?? throw new BusinessRuleException("CompanyAdmin role is not configured. Seed roles first.");

        var company = new Company
        {
            Name = cmd.CompanyName.Trim(),
            CompanyCode = $"JC{Guid.NewGuid():N}"[..8].ToUpperInvariant(),
            Industry = string.IsNullOrWhiteSpace(cmd.Industry) ? null : cmd.Industry.Trim(),
            CompanySize = Enum.TryParse<CompanySize>(cmd.CompanySize, ignoreCase: true, out var size) ? size : null,
            Status = CompanyStatus.Active,
            Verified = false,
        };

        var user = new User
        {
            Email = email,
            FullName = cmd.AdminFullName.Trim(),
            Phone = cmd.Phone.Trim(),
            PasswordHash = _hasher.Hash(cmd.Password),
            Status = UserStatus.PendingVerification,
        };
        user.UserRoles.Add(new UserRole { Role = role, Company = company, CreatedAt = DateTime.UtcNow });

        var otp = AuthSupport.GenerateOtp();
        _db.Companies.Add(company);
        _db.Users.Add(user);
        _db.VerificationTokens.Add(new VerificationToken
        {
            User = user,
            Channel = VerificationChannel.Email,
            CodeHash = _jwt.HashToken(otp),
            ExpiresAt = DateTime.UtcNow.AddMinutes(30),
            CreatedAt = DateTime.UtcNow,
        });
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Email OTP for {Email}: {Otp}", email, otp);

        return new RegisterResultDto { UserId = user.Id, Email = email, RequiresVerification = true };
    }
}
