using WindowsAlarmApp.Core.Models;

namespace WindowsAlarmApp.Core.Repositories;

/// <summary>
/// アラーム設定リポジトリインターフェース
/// </summary>
public interface IAlarmRepository : IRepository<AlarmConfig>
{
    /// <summary>
    /// 有効なアラーム設定を取得
    /// </summary>
    /// <returns>有効なアラーム設定のコレクション</returns>
    Task<IEnumerable<AlarmConfig>> GetEnabledAlarmsAsync();

    /// <summary>
    /// 指定時刻に実行すべきアラームを取得
    /// </summary>
    /// <param name="time">時刻</param>
    /// <returns>実行すべきアラームのコレクション</returns>
    Task<IEnumerable<AlarmConfig>> GetAlarmsForTimeAsync(TimeSpan time);

    /// <summary>
    /// 次回実行予定のアラームを取得
    /// </summary>
    /// <param name="count">取得する件数</param>
    /// <param name="holidays">祝日リスト</param>
    /// <returns>次回実行予定のアラームのコレクション</returns>
    Task<IEnumerable<(AlarmConfig alarm, DateTime? nextTime)>> GetUpcomingAlarmsAsync(
        int count = 5, 
        IEnumerable<Holiday>? holidays = null);

    /// <summary>
    /// 繰り返しパターンを含むアラーム設定を取得
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    /// <returns>繰り返しパターンを含むアラーム設定</returns>
    Task<AlarmConfig?> GetAlarmWithRepeatPatternAsync(int alarmId);

    /// <summary>
    /// アラームの実行を記録
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    /// <param name="executedAt">実行日時</param>
    Task RecordExecutionAsync(int alarmId, DateTime executedAt);

    /// <summary>
    /// アラームの有効/無効を切り替え
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    /// <param name="isEnabled">有効フラグ</param>
    Task ToggleAlarmAsync(int alarmId, bool isEnabled);

    /// <summary>
    /// 祝日スキップ設定を更新
    /// </summary>
    /// <param name="alarmId">アラームID</param>
    /// <param name="skipHolidays">祝日スキップフラグ</param>
    Task UpdateHolidaySkipAsync(int alarmId, bool skipHolidays);
}