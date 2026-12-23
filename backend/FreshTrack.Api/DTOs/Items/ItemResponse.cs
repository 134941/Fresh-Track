using FreshTrack.Api.Enums;

namespace FreshTrack.Api.DTOs.Items;

/// <summary>
/// 返回给前端的物品数据（包含动态算出来的剩余天数和临期状态）
/// </summary>
public class ItemResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ItemCategory Category { get; set; }
    public string? Location { get; set; }
    public int Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateOnly ExpireDate { get; set; }
    public int NotifyDaysBefore { get; set; }
    public UsageStatus UsageStatus { get; set; }
    public string? Notes { get; set; }

    // 以下两个字段不存数据库，每次按“今天（北京时间）”实时算出来
    public int DaysRemaining { get; set; }
    public ExpiryState ExpiryState { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
