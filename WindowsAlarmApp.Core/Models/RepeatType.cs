namespace WindowsAlarmApp.Core.Models;

/// <summary>
/// アラームの繰り返しタイプ
/// </summary>
public enum RepeatType
{
    /// <summary>
    /// 一回のみ
    /// </summary>
    Once,

    /// <summary>
    /// 毎日
    /// </summary>
    Daily,

    /// <summary>
    /// 平日のみ（月〜金）
    /// </summary>
    Weekdays,

    /// <summary>
    /// 週末のみ（土・日）
    /// </summary>
    Weekends,

    /// <summary>
    /// カスタム（曜日指定）
    /// </summary>
    Custom
}