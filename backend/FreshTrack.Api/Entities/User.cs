namespace FreshTrack.Api.Entities;

/// <summary>
/// 用户实体类 -> 对应数据库里的 Users 表
/// 每个属性就是表里的一列
/// </summary>
public class User
{
    public int Id { get; set; } // 主键，数据库自动递增 (1, 2, 3...)

    public string Username { get; set; } = string.Empty; // 登录用户名（唯一）

    public string PasswordHash { get; set; } = string.Empty; // 加密后的密码（绝不存明文）

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // 注册时间（统一存 UTC）

    // 导航属性：一个用户可以拥有多个物品（一对多关系）
    public List<Item> Items { get; set; } = [];
}
