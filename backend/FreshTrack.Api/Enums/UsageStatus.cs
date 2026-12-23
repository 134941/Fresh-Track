namespace FreshTrack.Api.Enums;

/// <summary>
/// 物品使用状态枚举
/// 注意：这是“人有没有用完它”，和“日期有没有过期”是两件独立的事
/// </summary>
public enum UsageStatus
{
    InUse = 0,     // 使用中
    Consumed = 1,  // 已用完
    Discarded = 2  // 已丢弃
}
