namespace WindowsAlarmApp.Core.Models;

/// <summary>
/// 祝日情報
/// </summary>
public class Holiday
{
    /// <summary>
    /// 祝日ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 祝日の日付
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// 祝日名
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 国コード（例：JP、US）
    /// </summary>
    public string Country { get; set; } = "JP";

    /// <summary>
    /// 祝日タイプ
    /// </summary>
    public HolidayType Type { get; set; }

    /// <summary>
    /// カスタム祝日かどうか
    /// </summary>
    public bool IsCustom { get; set; }

    /// <summary>
    /// 説明・備考
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 作成日時
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新日時
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 年度を取得
    /// </summary>
    public int Year => Date.Year;

    /// <summary>
    /// 指定された日付が祝日かどうかを判定
    /// </summary>
    /// <param name="date">判定する日付</param>
    /// <returns>祝日の場合はtrue</returns>
    public bool IsHoliday(DateTime date)
    {
        return Date.Date == date.Date;
    }

    /// <summary>
    /// 振替休日を計算（日本の祝日法に基づく）
    /// </summary>
    /// <returns>振替休日が必要な場合はその日付、不要な場合はnull</returns>
    public DateTime? CalculateSubstituteHoliday()
    {
        // 日本の場合のみ振替休日を計算
        if (Country != "JP")
            return null;

        // 祝日が日曜日の場合、翌日（月曜日）が振替休日
        if (Date.DayOfWeek == DayOfWeek.Sunday)
        {
            return Date.AddDays(1);
        }

        return null;
    }
}