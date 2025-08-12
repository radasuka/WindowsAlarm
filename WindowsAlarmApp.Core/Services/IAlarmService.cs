using WindowsAlarmApp.Core.Models;

namespace WindowsAlarmApp.Core.Services;

/// <summary>
/// アラームサービスインターフェース
/// </summary>
public interface IAlarmService
{
    /// <summary>
    /// アラームを作成
    /// </summary>
    /// <param name="alarmConfig">アラーム設定</param>
    /// <returns>作成されたアラーム</returns>
    Task<AlarmConfig> CreateAlarmAsync(AlarmConfig alarmConfig);

    /// <summary>
    /// アラームを更新
    /// </summary>
    /// <param name="alarmConfig">アラーム設定</param>
    /// <returns>更新されたアラーム</returns>
    Task<AlarmConfig> UpdateAlarmAsync(AlarmConfig alarmConfig);

    /// <summary>
    /// アラームを削除
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    Task DeleteAlarmAsync(int alarmId);

    /// <summary>
    /// アラームを取得
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    /// <returns>アラーム設定</returns>
    Task<AlarmConfig?> GetAlarmAsync(int alarmId);

    /// <summary>
    /// すべてのアラームを取得
    /// </summary>
    /// <returns>アラーム設定のコレクション</returns>
    Task<IEnumerable<AlarmConfig>> GetAllAlarmsAsync();

    /// <summary>
    /// 有効なアラームを取得
    /// </summary>
    /// <returns>有効なアラーム設定のコレクション</returns>
    Task<IEnumerable<AlarmConfig>> GetEnabledAlarmsAsync();

    /// <summary>
    /// アラームの有効/無効を切り替え
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    /// <param name="isEnabled">有効フラグ</param>
    Task ToggleAlarmAsync(int alarmId, bool isEnabled);

    /// <summary>
    /// 次回アラーム時刻を計算
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    /// <returns>次回アラーム時刻</returns>
    Task<DateTime?> GetNextAlarmTimeAsync(int alarmId);

    /// <summary>
    /// 今日実行されるアラームを取得
    /// </summary>
    /// <returns>今日実行されるアラームのコレクション</returns>
    Task<IEnumerable<AlarmConfig>> GetTodayAlarmsAsync();

    /// <summary>
    /// アラームを実行
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    Task ExecuteAlarmAsync(int alarmId);

    /// <summary>
    /// スヌーズを設定
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    /// <param name="minutes">スヌーズ時間（分）</param>
    Task SnoozeAlarmAsync(int alarmId, int? minutes = null);

    /// <summary>
    /// アラームを停止
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    Task StopAlarmAsync(int alarmId);

    /// <summary>
    /// タスクスケジューラーに登録
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    Task RegisterToTaskSchedulerAsync(int alarmId);

    /// <summary>
    /// タスクスケジューラーから削除
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    Task UnregisterFromTaskSchedulerAsync(int alarmId);
}