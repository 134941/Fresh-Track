using FreshTrack.Api.Data;
using FreshTrack.Api.DTOs.Auth;
using FreshTrack.Api.Entities;
using FreshTrack.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FreshTrack.Api.Controllers;

/// <summary>
/// 用户认证接口：注册、登录、查看当前登录状态
/// </summary>
[ApiController]
[Route("api/[controller]")] // 路径自动映射为 /api/auth
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly JwtTokenService _jwtTokenService;
    private readonly ICurrentUser _currentUser;

    // 构造函数注入：ASP.NET Core 会自动把注册好的依赖传进来
    public AuthController(
        AppDbContext db,
        IPasswordHasher<User> passwordHasher,
        JwtTokenService jwtTokenService,
        ICurrentUser currentUser)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _currentUser = currentUser;
    }

    /// <summary>
    /// 用户注册：POST /api/auth/register
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var username = request.Username.Trim();

        // 0.校验密码不能和用户名相同
        if (string.Equals(username, request.Password, StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "密码不安全",
                Detail = "密码不能与用户名相同，请更换密码。",
                Status = StatusCodes.Status400BadRequest
            });
        }

        // 1. 检查用户名是否已被占用
        var exists = await _db.Users.AnyAsync(u => u.Username == username);
        if (exists)
        {
            return Conflict(new ProblemDetails
            {
                Title = "用户名已存在",
                Detail = $"用户名 \"{username}\" 已被注册，请换一个。",
                Status = StatusCodes.Status409Conflict
            });
        }

        // 2. 创建用户对象并加密密码（绝不存明文）
        var user = new User
        {
            Username = username,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        // 3. 写入数据库（捕获并发注册触发的唯一索引冲突，避免返回 500）
        _db.Users.Add(user);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException sqliteEx && sqliteEx.SqliteErrorCode == 19)
        {
            return Conflict(new ProblemDetails
            {
                Title = "用户名已存在",
                Detail = $"用户名 \"{username}\" 已被注册，请换一个。",
                Status = StatusCodes.Status409Conflict
            });
        }

        // 4. 注册成功后直接签发 JWT，省得用户再登录一次
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(user);

        return Created(string.Empty, new AuthResponse
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            UserId = user.Id,
            Username = user.Username
        });
    }

    /// <summary>
    /// 用户登录：POST /api/auth/login（已接入限流，防暴力破解密码）
    /// </summary>
    [EnableRateLimiting("login")]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var username = request.Username.Trim();

        // 1. 按用户名查找用户
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user is null)
        {
            return Unauthorized(new ProblemDetails
            {
                Title = "登录失败",
                Detail = "用户名或密码错误。",
                Status = StatusCodes.Status401Unauthorized
            });
        }

        // 2. 校验密码哈希
        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new ProblemDetails
            {
                Title = "登录失败",
                Detail = "用户名或密码错误。",
                Status = StatusCodes.Status401Unauthorized
            });
        }

        // 3. 验证通过，签发 JWT 令牌
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(user);

        return Ok(new AuthResponse
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            UserId = user.Id,
            Username = user.Username
        });
    }

    /// <summary>
    /// 获取当前登录用户信息：GET /api/auth/me
    /// [Authorize] 表示必须携带有效 JWT 令牌才能访问
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            userId = _currentUser.UserId,
            username = _currentUser.Username
        });
    }
}
