namespace FreshTrack.Api.Enums;

/// <summary>
/// 物品分类枚举（数据库里存的是对应的数字 1~5）
/// </summary>
public enum ItemCategory
{
    Food = 1,             // 食品
    Medicine = 2,         // 药品
    Skincare = 3,         // 护肤品
    DailyNecessities = 4, // 日用品
    Other = 5             // 其他
}
