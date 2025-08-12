namespace WindowsAlarmApp.Core.Services;

/// <summary>
/// 通知サービスインターフェース
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// トースト通知を表示
    /// </summary>
    /// <param name="title">タイトル</param>
    /// <param name="message">メッセージ</param>
    /// <param name="imageUri">画像URI（オプション）</param>
    Task ShowToastNotificationAsync(string title, string message, string? imageUri = null);

    /// <summary>
    /// アラーム通知を表示
    /// </summary>
    /// <param name="alarmName">アラーム名</param>
    /// <param name="time">アラーム時刻</param>
    /// <param name="snoozeOptions">スヌーズオプション（分）</param>
    Task ShowAlarmNotificationAsync(string alarmName, TimeSpan time, int[]? snoozeOptions = null);

    /// <summary>
    /// 通知を削除
    /// </summary>
    /// <param name="notificationId">通知ID</param>
    Task RemoveNotificationAsync(string notificationId);

    /// <summary>
    /// すべての通知を削除
    /// </summary>
    Task ClearAllNotificationsAsync();

    /// <summary>
    /// 通知音を再生
    /// </summary>
    /// <param name="soundUri">音声ファイルURI</param>
    Task PlayNotificationSoundAsync(string? soundUri = null);

    /// <summary>
    /// 通知音を停止
    /// </summary>
    Task StopNotificationSoundAsync();

    /// <summary>
    /// 通知権限を確認
    /// </summary>
    /// <returns>権限がある場合はtrue</returns>
    Task<bool> CheckNotificationPermissionAsync();

    /// <summary>
    /// 通知権限をリクエスト
    /// </summary>
    /// <returns>権限が付与された場合はtrue</returns>
    Task<bool> RequestNotificationPermissionAsync();

    /// <summary>
    /// スケジュール通知を設定
    /// </summary>
    /// <param name="notificationId">通知ID</param>
    /// <param name="title">タイトル</param>
    /// <param name="message">メッセージ</param>
    /// <param name="scheduledTime">スケジュール時刻</param>
    Task ScheduleNotificationAsync(string notificationId, string title, string message, DateTime scheduledTime);

    /// <summary>
    /// スケジュール通知をキャンセル
    /// </summary>
    /// <param name="notificationId">通知ID</param>
    Task CancelScheduledNotificationAsync(string notificationId);
}