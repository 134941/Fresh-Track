using FreshTrack.Api.Enums;

namespace FreshTrack.Api.Entities;

/// <summary>
/// 物品实体类 -> 对应数据库里的 Items 表
/// </summary>
public class Item
{
    public int Id { get; set; } // 物品主键

    public int UserId { get; set; } // 外键：标记这个物品属于哪个用户
    public User? User { get; set; } // 导航属性：指向所属用户对象

    public string Name { get; set; } = string.Empty; // 物品名称（如：鲜牛奶）

    public ItemCategory Category { get; set; } = ItemCategory.Other; // 分类枚举

    public string? Location { get; set; } // 存放位置（可为空，如：冰箱冷藏）

    public int Quantity { get; set; } = 1; // 数量

    public string Unit { get; set; } = "个"; // 单位（瓶、盒、袋、个）

    public DateOnly ExpireDate { get; set; } // 过期日期（只存年月日，最后有效日）

    public int NotifyDaysBefore { get; set; } = 7; // 提前几天预警

    public UsageStatus UsageStatus { get; set; } = UsageStatus.InUse; // 使用状态

    public string? Notes { get; set; } // 备注（可为空）

    public DateTime? DeletedAt { get; set; } // 软删除时间（null 表示未删除）

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // 创建时间
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow; // 最后更新时间
}
