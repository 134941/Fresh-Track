using FreshTrack.Api.Enums;

namespace FreshTrack.Api.Services;

/// <summary>
/// 临期状态计算器（纯业务规则，不依赖数据库，后续极易写单元测试）
/// </summary>
public static class ExpiryCalculator
{
    /// <summary>
    /// 获取北京时间“今天”的日期（UTC+8）
    /// 避免服务器部署在 UTC 时区导致凌晨日期偏差
    /// </summary>
    public static DateOnly GetBeijingToday()
    {
        var beijingNow = DateTime.UtcNow.AddHours(8);
        return DateOnly.FromDateTime(beijingNow);
    }

    /// <summary>
    /// 计算剩余天数与临期状态
    /// 规则：过期日期为最后有效日
    ///   - 剩余天数 < 0              -> 已过期 (Expired)
    ///   - 0 <= 剩余天数 <= 预警天数  -> 即将过期 (ExpiringSoon)
    ///   - 剩余天数 > 预警天数        -> 正常 (Normal)
    /// </summary>
    public static (int DaysRemaining, ExpiryState State) Calculate(
        DateOnly expireDate,
        int notifyDaysBefore,
        DateOnly? todayOverride = null)
    {
        var today = todayOverride ?? GetBeijingToday();
        var daysRemaining = expireDate.DayNumber - today.DayNumber;

        var state = daysRemaining switch
        {
            < 0 => ExpiryState.Expired,
            _ when daysRemaining <= notifyDaysBefore => ExpiryState.ExpiringSoon,
            _ => ExpiryState.Normal
        };

        return (daysRemaining, state);
    }
}
