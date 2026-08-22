using LegalFlow.Core.Features.RefreshTokenFeature.Command.Models;
using LegalFlow.Entities.Enums.Users;
using LegalFlow.Entities.Helpers;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using SecurityClaim = System.Security.Claims.Claim;

namespace LegalFlow.Core.Features.RefreshTokenFeature.Command.Handlers;

public class RefreshTokenCommandHandler : ResponseHandler,
    IRequestHandler<RefreshTokenCommand, Response<JwtAuthResult>>,
    IRequestHandler<GenerateRefreshTokenCommand, Response<JwtAuthResult>>
{
    #region Fields
    private readonly IStringLocalizer<SharedResources> _stringLocalizer;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IRepositoryManager _repositoryManager;
    private readonly JwtSettings _jwtSettings;

    #endregion

    #region Constructors
    public RefreshTokenCommandHandler(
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

    public async Task<Response<JwtAuthResult>> Handle(GenerateRefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var (jwtToken, accessToken) = await GenerateJWTToken(request.User);
        var refreshToken = GetRefreshToken(request.User.Email);
        var userRefreshToken = new UserRefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = request.User.Id,
            Token = refreshToken.TokenString,
            JwtId = jwtToken.Id!,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpireDate),
            IsUsed = false,
            IsRevoked = false
        };
        await _repositoryManager.RefreshTokenRepository.AddAsync(userRefreshToken);
        await _repositoryManager.SaveChangesAsync();

        var response = new JwtAuthResult();
        response.RefreshToken = refreshToken;
        response.AccessToken = accessToken;

        return Success(response);
    }
    public async Task<Response<JwtAuthResult>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // 1. Find refresh token
        var storedToken = await _repositoryManager.RefreshTokenRepository
            .GetTableNoTracking()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Token == request.RefreshToken, cancellationToken);

        if (storedToken is null)
        {
            return Unauthorized<JwtAuthResult>(
                _stringLocalizer[SharedResourcesKeys.RefreshTokenIsNotFound]);
        }

        // 2. Validate token
        if (storedToken.IsRevoked)
        {
            return Unauthorized<JwtAuthResult>("خطأ");
        }

        if (storedToken.IsUsed)
        {
            return Unauthorized<JwtAuthResult>("خطأ");
        }

        if (storedToken.ExpiresAt <= DateTime.UtcNow)
        {
            storedToken.IsRevoked = true;
            storedToken.RevokedAt = DateTime.UtcNow;

            await _repositoryManager.RefreshTokenRepository.UpdateAsync(storedToken);

            return Unauthorized<JwtAuthResult>(
                _stringLocalizer[SharedResourcesKeys.RefreshTokenIsExpired]);
        }

        var user = storedToken.User;

        if (user is null)
        {
            return NotFound<JwtAuthResult>();
        }

        // 3. Generate new access token
        var (jwtToken, accessToken) = await GenerateJWTToken(user);

        // 4. Generate new refresh token
        var newRefreshToken = GetRefreshToken(user.Email!);

        // 5. Rotate old refresh token
        storedToken.IsUsed = true;
        storedToken.IsRevoked = true;
        storedToken.RevokedAt = DateTime.UtcNow;

        await _repositoryManager.RefreshTokenRepository.UpdateAsync(storedToken);

        // 6. Save new refresh token
        var refreshTokenEntity = new UserRefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = newRefreshToken.TokenString,
            JwtId = jwtToken.Id!,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpireDate),
            IsRevoked = false,
            IsUsed = false
        };

        await _repositoryManager.RefreshTokenRepository.AddAsync(refreshTokenEntity);
        await _repositoryManager.SaveChangesAsync();
        // 7. Return tokens
        return Success(new JwtAuthResult
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken
        });
    }
    #region Helpers

    #region generate

    private async Task<(JwtSecurityToken, string)> GenerateJWTToken(User user)
    {
        var claims = await GetClaims(user);
        var jwtToken = new JwtSecurityToken(
            _jwtSettings.Issuer,
            _jwtSettings.Audience,
            claims,
            expires: DateTime.Now.AddDays(_jwtSettings.AccessTokenExpireDate),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_jwtSettings.Secret)),
            SecurityAlgorithms.HmacSha256));
        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        return (jwtToken, accessToken);
    }
    public async Task<JwtAuthResult> GetRefreshToken(User user, JwtSecurityToken jwtToken, DateTime? expiryDate, string refreshToken)
    {
        var (jwtSecurityToken, newToken) = await GenerateJWTToken(user);
        var response = new JwtAuthResult();
        response.AccessToken = newToken;
        var refreshTokenResult = new RefreshToken();
        refreshTokenResult.Email = jwtToken.Claims.FirstOrDefault(x => x.Type == nameof(UserClaimModel.Email)).Value;
        refreshTokenResult.DisplayName = user?.Name ?? "Unknown";
        refreshTokenResult.TokenString = refreshToken;
        refreshTokenResult.ExpireAt = (DateTime)expiryDate;
        response.RefreshToken = refreshTokenResult;
        return response;

    }
    private RefreshToken GetRefreshToken(string email)
    {
        var refreshToken = new RefreshToken
        {
            ExpireAt = DateTime.Now.AddDays(_jwtSettings.RefreshTokenExpireDate),
            Email = email,
            DisplayName = email,
            TokenString = GenerateRefreshToken()
        };
        return refreshToken;
    }
    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        var randomNumberGenerate = RandomNumberGenerator.Create();
        randomNumberGenerate.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
    public async Task<List<SecurityClaim>> GetClaims(User user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<SecurityClaim>()
        {
            new SecurityClaim(ClaimTypes.Name,user.Name ?? ""),
            new SecurityClaim(ClaimTypes.NameIdentifier,user.UserName ?? ""),
            new SecurityClaim(ClaimTypes.Email,user.Email ?? ""),
            new SecurityClaim(nameof(UserClaimModel.PhoneNumber), user.PhoneNumber ?? ""),
            new SecurityClaim(nameof(UserClaimModel.Id), user.Id.ToString() ?? ""),
            new SecurityClaim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString() ?? "")
        };

        foreach (var role in roles)
        {
            claims.Add(new SecurityClaim(ClaimTypes.Role, role));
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

        claims.Add(new SecurityClaim(nameof(UserClaimModel.IsSupervisor), isSupervisor.ToString()));
        claims.Add(new SecurityClaim(nameof(UserClaimModel.SupervisorLawyerId), supervisorLawyerId));
        claims.Add(new SecurityClaim(nameof(UserClaimModel.SupervisorName), supervisorName));

        var userClaims = await _userManager.GetClaimsAsync(user);

        claims.AddRange(userClaims);

        return claims;
    }
    #endregion


    #endregion
    #endregion
}
