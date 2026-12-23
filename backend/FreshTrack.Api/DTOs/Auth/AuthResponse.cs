namespace FreshTrack.Api.DTOs.Auth;

/// <summary>
/// 登录成功后的返回数据（绝不包含 PasswordHash）
/// </summary>
public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
}
