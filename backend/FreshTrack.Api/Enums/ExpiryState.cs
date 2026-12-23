namespace FreshTrack.Api.Enums;

/// <summary>
/// 物品临期状态（不存数据库，每次查询时根据今天日期动态计算）
/// </summary>
public enum ExpiryState
{
    Expired = 0,       // 已过期（剩余天数 < 0）
    ExpiringSoon = 1,  // 即将过期（0 <= 剩余天数 <= 提前预警天数）
    Normal = 2         // 正常（剩余天数 > 提前预警天数）
}
