using System.ComponentModel.DataAnnotations;

namespace FreshTrack.Api.DTOs.Auth;

/// <summary>
/// 注册请求参数（DTO = 安检员，只接收允许的字段并自动校验格式）
/// </summary>
public class RegisterRequest
{
    [Required(ErrorMessage = "用户名不能为空")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "用户名长度需在 3~50 个字符之间")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "密码不能为空")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "密码长度至少 6 位")]
    public string Password { get; set; } = string.Empty;
}
