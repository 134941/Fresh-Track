using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FreshTrack.Api.Entities;
using Microsoft.IdentityModel.Tokens;

namespace FreshTrack.Api.Services;

/// <summary>
/// 负责签发 JWT 通行证（Token）
/// 可以把 JWT 理解成“带防伪印章的门禁卡”，里面写着你的 UserId 和有效期
/// </summary>
public class JwtTokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, DateTime ExpiresAtUtc) GenerateToken(User user)
    {
        var key = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("未配置 Jwt:Key");
        var issuer = _configuration["Jwt:Issuer"] ?? "FreshTrack.Api";
        var audience = _configuration["Jwt:Audience"] ?? "FreshTrack.Client";
        var expireMinutes = int.TryParse(_configuration["Jwt:ExpireMinutes"], out var mins)
            ? mins
            : 120;

        // 写进“门禁卡”里的身份信息（Claims）
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };

        // 用后端保密的密钥制作防伪签名
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var expiresAtUtc = DateTime.UtcNow.AddMinutes(expireMinutes);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
