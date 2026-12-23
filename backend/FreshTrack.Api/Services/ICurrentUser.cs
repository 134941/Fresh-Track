namespace FreshTrack.Api.Services;

/// <summary>
/// 当前登录用户信息接口
/// 用来在后端任何地方（包括数据库过滤器）方便地获取“当前是谁在发请求”
/// </summary>
public interface ICurrentUser
{
    int? UserId { get; }
    string? Username { get; }
}
