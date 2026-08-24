using LegalFlow.Core.Features.Authentication.Command.Models;
using LegalFlow.Entities.Enums.Users;
using LegalFlow.Entities.Helpers;
using LegalFlow.Entities.Models.Users;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;

namespace LegalFlow.Core.Features.Authentication.Command.Handlers;

public class AuthenticationCommandHandler : ResponseHandler,
    IRequestHandler<SignInCommand, Response<JwtAuthResult>>,
    IRequestHandler<LogoutCommand, Response<string>>
{
    #region Fields
    private readonly IStringLocalizer<SharedResources> _stringLocalizer;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IRepositoryManager _repositoryManager;
    private readonly JwtSettings _jwtSettings;
    #endregion

    #region Constructors
    public AuthenticationCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        IRepositoryManager repositoryManager,
        JwtSettings jwtSettings) : base(stringLocalizer)
    {
        _stringLocalizer = stringLocalizer;
        _userManager = userManager;
        _signInManager = signInManager;
        _repositoryManager = repositoryManager;
        _jwtSettings = jwtSettings;
    }
    #endregion

    #region Handle Functions
    public async Task<Response<JwtAuthResult>> Handle(SignInCommand request, CancellationToken cancellationToken)
    {
        // 1. Fetch user with AsNoTracking for improved read performance
        var user = await _userManager.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (user == null)
            return BadRequest<JwtAuthResult>(_stringLocalizer[SharedResourcesKeys.UserNameIsNotExist]);

        // 2. Validate password
        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!signInResult.Succeeded)
            return BadRequest<JwtAuthResult>(_stringLocalizer[SharedResourcesKeys.PasswordNotCorrect]);

        // 3. Status and email verifications
        if (!user.EmailConfirmed)
            return BadRequest<JwtAuthResult>(_stringLocalizer[SharedResourcesKeys.EmailNotConfirmed]);

        if (user.Status == UserStatus.Pending)
        {
            return BadRequest<JwtAuthResult>(_stringLocalizer[SharedResourcesKeys.UserIsPending]
                ?? "حسابك قيد المراجعة والاعتماد من الإدارة.");
        }

        if (user.Status == UserStatus.Deactivated || user.Status == UserStatus.Suspended)
        {
            return BadRequest<JwtAuthResult>(_stringLocalizer[SharedResourcesKeys.UserIsInactive]
                ?? "هذا الحساب معطل أو تم إيقافه.");
        }

        // 4. Token Generation & Persistence
        var (jwtToken, accessToken) = await GenerateJWTToken(user);
        var refreshToken = GetRefreshToken(user.Email!);

        var userRefreshToken = new UserRefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken.TokenString,
            JwtId = jwtToken.Id!,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpireDate),
            IsUsed = false,
            IsRevoked = false
        };

        await _repositoryManager.RefreshTokenRepository.AddAsync(userRefreshToken);
        await _repositoryManager.SaveChangesAsync();

        return Success(new JwtAuthResult
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        });
    }

    public async Task<Response<string>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await _signInManager.SignOutAsync();

            // إلغاء الـ refresh token في الداتابيز.
            // من غير الخطوة دي كان الـ token يفضل صالح بعد الخروج،
            // فأول refresh يرجّع access token جديد لنفس الحساب.
            if (!string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                var storedTokens = await _repositoryManager.RefreshTokenRepository
                    .GetTableAsTracking()
                    .Where(t => t.Token == request.RefreshToken && !t.IsRevoked)
                    .ToListAsync(cancellationToken);

                foreach (var token in storedTokens)
                {
                    token.IsRevoked = true;
                    token.RevokedAt = DateTime.UtcNow;
                }

                if (storedTokens.Count > 0)
                    await _repositoryManager.SaveChangesAsync();
            }

            return Success<string>(null, message: "تم تسجيل الخروج بنجاح");
        }
        catch (Exception)
        {
            return BadRequest<string>("فشل في تسجيل الخروج");
        }
    }
    #endregion

    #region Token Helpers
    private async Task<(JwtSecurityToken, string)> GenerateJWTToken(User user)
    {
        var claims = await GetClaims(user);
        var now = DateTime.UtcNow;

        var jwtToken = new JwtSecurityToken(
            _jwtSettings.Issuer,
            _jwtSettings.Audience,
            claims,
            expires: now.AddDays(_jwtSettings.AccessTokenExpireDate),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret)),
                SecurityAlgorithms.HmacSha256)
        );

        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        return (jwtToken, accessToken);
    }

    private RefreshToken GetRefreshToken(string email)
    {
        return new RefreshToken
        {
            ExpireAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpireDate),
            Email = email,
            DisplayName = email,
            TokenString = GenerateRefreshToken()
        };
    }

    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public async Task<List<Claim>> GetClaims(User user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.Name ?? ""),
            new(ClaimTypes.NameIdentifier, user.UserName ?? ""),
            new(ClaimTypes.Email, user.Email ?? ""),
            new(nameof(UserClaimModel.PhoneNumber), user.PhoneNumber ?? ""),
            new(nameof(UserClaimModel.Id), user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var isSupervisor = true;
        string supervisorLawyerId = "";
        string supervisorName = "";
        if (roles.Contains(nameof(UserRole.Lawyer)))
        {
            var lawyer = await _repositoryManager.LawyerRepository
                .GetTableNoTracking()
                .FirstOrDefaultAsync(l => l.Id == user.Id);
            isSupervisor = lawyer == null || lawyer.SupervisorLawyerId == null;

            if (lawyer?.SupervisorLawyerId != null)
            {
                supervisorLawyerId = lawyer.SupervisorLawyerId.Value.ToString();
                var supervisor = await _repositoryManager.LawyerRepository
                    .GetTableNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == lawyer.SupervisorLawyerId.Value);
                supervisorName = supervisor?.Name ?? "";
            }
        }

        claims.Add(new Claim(nameof(UserClaimModel.IsSupervisor), isSupervisor.ToString()));
        claims.Add(new Claim(nameof(UserClaimModel.SupervisorLawyerId), supervisorLawyerId));
        claims.Add(new Claim(nameof(UserClaimModel.SupervisorName), supervisorName));

        var userClaims = await _userManager.GetClaimsAsync(user);
        claims.AddRange(userClaims);

        return claims;
    }
    #endregion
}