namespace WindowsAlarmApp.Core.Models;

/// <summary>
/// アラーム設定
/// </summary>
public class AlarmConfig
{
    /// <summary>
    /// アラームID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// アラーム名
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// アラーム時刻
    /// </summary>
    public TimeSpan Time { get; set; }

    /// <summary>
    /// 繰り返しパターン
    /// </summary>
    public RepeatPattern? RepeatPattern { get; set; }

    /// <summary>
    /// 音声ファイルパス
    /// </summary>
    public string? SoundFile { get; set; }

    /// <summary>
    /// 有効/無効フラグ
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 祝日をスキップするか
    /// </summary>
    public bool SkipHolidays { get; set; } = true;

    /// <summary>
    /// スリープから起動するか
    /// </summary>
    public bool EnableWakeFromSleep { get; set; } = false;

    /// <summary>
    /// スヌーズ間隔（分）
    /// </summary>
    public int SnoozeMinutes { get; set; } = 5;

    /// <summary>
    /// スヌーズ最大回数
    /// </summary>
    public int MaxSnoozeCount { get; set; } = 3;

    /// <summary>
    /// 起動モード
    /// </summary>
    public WakeUpMode WakeMode { get; set; } = WakeUpMode.AwakeOnly;

    /// <summary>
    /// 音量（0-100）
    /// </summary>
    public int Volume { get; set; } = 50;

    /// <summary>
    /// フェードイン時間（秒）
    /// </summary>
    public int FadeInSeconds { get; set; } = 0;

    /// <summary>
    /// 作成日時
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新日時
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// 最後に実行された日時
    /// </summary>
    public DateTime? LastExecutedAt { get; set; }

    /// <summary>
    /// 次回アラーム日時を計算
    /// </summary>
    /// <param name="fromDate">計算開始日（省略時は現在日時）</param>
    /// <param name="holidays">祝日リスト</param>
    /// <returns>次回アラーム日時、なければnull</returns>
    public DateTime? GetNextAlarmTime(DateTime? fromDate = null, IEnumerable<Holiday>? holidays = null)
    {
        if (!IsEnabled || RepeatPattern == null)
            return null;

        var startDate = fromDate ?? DateTime.Now;
        var targetDate = startDate.Date;
        var alarmDateTime = targetDate.Add(Time);

        // 今日のアラーム時刻を過ぎている場合は翌日から検索
        if (alarmDateTime <= startDate)
        {
            targetDate = targetDate.AddDays(1);
        }

        // 最大365日先まで検索
        for (int i = 0; i < 365; i++)
        {
            var checkDate = targetDate.AddDays(i);
            var checkDateTime = checkDate.Add(Time);

            // 繰り返しパターンに一致するか確認
            if (!RepeatPattern.IsMatchDate(checkDate))
                continue;

            // 祝日スキップが有効な場合は祝日チェック
            if (SkipHolidays && holidays != null)
            {
                if (holidays.Any(h => h.IsHoliday(checkDate)))
                    continue;
            }

            return checkDateTime;
        }

        return null;
    }

    /// <summary>
    /// アラームが実行可能かどうかを判定
    /// </summary>
    /// <param name="currentTime">現在時刻</param>
    /// <param name="holidays">祝日リスト</param>
    /// <returns>実行可能な場合はtrue</returns>
    public bool ShouldExecute(DateTime currentTime, IEnumerable<Holiday>? holidays = null)
    {
        if (!IsEnabled)
            return false;

        // 時刻が一致しているか（分単位で判定）
        if (currentTime.TimeOfDay.Hours != Time.Hours || currentTime.TimeOfDay.Minutes != Time.Minutes)
            return false;

        // 繰り返しパターンチェック
        if (RepeatPattern != null && !RepeatPattern.IsMatchDate(currentTime))
            return false;

        // 祝日チェック
        if (SkipHolidays && holidays != null)
        {
            if (holidays.Any(h => h.IsHoliday(currentTime)))
                return false;
        }

        return true;
    }
}