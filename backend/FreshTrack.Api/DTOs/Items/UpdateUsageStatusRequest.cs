using System.ComponentModel.DataAnnotations;
using FreshTrack.Api.Enums;

namespace FreshTrack.Api.DTOs.Items;

/// <summary>
/// 快捷更新物品使用状态（如点击“已用完”或“已丢弃”）
/// </summary>
public class UpdateUsageStatusRequest
{
    [Required(ErrorMessage = "请指定使用状态")]
    [EnumDataType(typeof(UsageStatus), ErrorMessage = "非法的使用状态")]
    public UsageStatus? UsageStatus { get; set; }
}
