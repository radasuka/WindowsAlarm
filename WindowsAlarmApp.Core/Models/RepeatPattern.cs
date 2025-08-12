namespace WindowsAlarmApp.Core.Models;

/// <summary>
/// アラームの繰り返しパターン設定
/// </summary>
public class RepeatPattern
{
    /// <summary>
    /// 繰り返しパターンID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 繰り返しタイプ
    /// </summary>
    public RepeatType Type { get; set; }

    /// <summary>
    /// 選択された曜日（カスタム設定時に使用）
    /// </summary>
    public List<DayOfWeek> SelectedDays { get; set; } = new();

    /// <summary>
    /// 開始日（オプション）
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// 終了日（オプション）
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 繰り返し間隔（日数）
    /// 例：2 = 隔日、7 = 毎週、14 = 隔週
    /// </summary>
    public int IntervalDays { get; set; } = 1;

    /// <summary>
    /// アラーム設定ID（外部キー）
    /// </summary>
    public int AlarmConfigId { get; set; }

    /// <summary>
    /// 指定された日付がこのパターンに一致するかを判定
    /// </summary>
    /// <param name="date">判定する日付</param>
    /// <returns>一致する場合はtrue</returns>
    public bool IsMatchDate(DateTime date)
    {
        // 期間外チェック
        if (StartDate.HasValue && date.Date < StartDate.Value.Date)
            return false;
        if (EndDate.HasValue && date.Date > EndDate.Value.Date)
            return false;

        // タイプ別判定
        return Type switch
        {
            RepeatType.Once => StartDate.HasValue && date.Date == StartDate.Value.Date,
            RepeatType.Daily => true,
            RepeatType.Weekdays => date.DayOfWeek >= DayOfWeek.Monday && date.DayOfWeek <= DayOfWeek.Friday,
            RepeatType.Weekends => date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday,
            RepeatType.Custom => SelectedDays.Contains(date.DayOfWeek),
            _ => false
        };
    }
}