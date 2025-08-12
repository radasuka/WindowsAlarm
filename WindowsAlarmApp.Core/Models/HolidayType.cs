namespace WindowsAlarmApp.Core.Models;

/// <summary>
/// 祝日の種類
/// </summary>
public enum HolidayType
{
    /// <summary>
    /// 固定祝日（毎年同じ日付）
    /// </summary>
    Fixed,

    /// <summary>
    /// 移動祝日（ハッピーマンデーなど）
    /// </summary>
    Movable,

    /// <summary>
    /// 振替休日
    /// </summary>
    Substitute,

    /// <summary>
    /// カスタム祝日（ユーザー定義）
    /// </summary>
    Custom
}