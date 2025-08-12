namespace WindowsAlarmApp.Core.Models;

/// <summary>
/// アラーム起動モード
/// </summary>
public enum WakeUpMode
{
    /// <summary>
    /// PCが起動中のみ動作
    /// </summary>
    AwakeOnly,

    /// <summary>
    /// スリープから自動起動して動作
    /// </summary>
    WakeFromSleep,

    /// <summary>
    /// 手動起動時のみ動作
    /// </summary>
    ManualOnly
}