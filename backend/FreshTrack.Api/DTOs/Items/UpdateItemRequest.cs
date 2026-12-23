using System.ComponentModel.DataAnnotations;
using FreshTrack.Api.Enums;

namespace FreshTrack.Api.DTOs.Items;

/// <summary>
/// 修改物品请求参数
/// </summary>
public class UpdateItemRequest
{
    [Required(ErrorMessage = "物品名称不能为空")]
    [StringLength(100, ErrorMessage = "物品名称不能超过 100 个字符")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "请选择物品分类")]
    [EnumDataType(typeof(ItemCategory), ErrorMessage = "非法的物品分类")]
    public ItemCategory? Category { get; set; }

    [StringLength(50, ErrorMessage = "存放位置不能超过 50 个字符")]
    public string? Location { get; set; }

    [Range(1, 9999, ErrorMessage = "数量必须在 1~9999 之间")]
    public int Quantity { get; set; } = 1;

    [Required(ErrorMessage = "单位不能为空")]
    [StringLength(20, ErrorMessage = "单位不能超过 20 个字符")]
    public string Unit { get; set; } = "个";

    [Required(ErrorMessage = "请选择过期日期")]
    public DateOnly? ExpireDate { get; set; }

    [Range(0, 365, ErrorMessage = "提前预警天数必须在 0~365 之间")]
    public int NotifyDaysBefore { get; set; } = 7;

    [StringLength(500, ErrorMessage = "备注不能超过 500 个字符")]
    public string? Notes { get; set; }
}
