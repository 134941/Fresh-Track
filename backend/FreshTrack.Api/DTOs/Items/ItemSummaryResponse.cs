namespace FreshTrack.Api.DTOs.Items;

/// <summary>
/// 首页顶部统计看板数据
/// </summary>
public class ItemSummaryResponse
{
    public int TotalInUse { get; set; }        // 在用物品总数
    public int ExpiringSoonCount { get; set; } // 即将过期数
    public int ExpiredCount { get; set; }      // 已过期数
}
