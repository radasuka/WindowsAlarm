using WindowsAlarmApp.Core.Models;

namespace WindowsAlarmApp.Core.Repositories;

/// <summary>
/// 祝日リポジトリインターフェース
/// </summary>
public interface IHolidayRepository : IRepository<Holiday>
{
    /// <summary>
    /// 指定年の祝日を取得
    /// </summary>
    /// <param name="year">年</param>
    /// <param name="country">国コード（省略時は"JP"）</param>
    /// <returns>祝日のコレクション</returns>
    Task<IEnumerable<Holiday>> GetHolidaysByYearAsync(int year, string country = "JP");

    /// <summary>
    /// 指定期間の祝日を取得
    /// </summary>
    /// <param name="startDate">開始日</param>
    /// <param name="endDate">終了日</param>
    /// <param name="country">国コード（省略時は"JP"）</param>
    /// <returns>祝日のコレクション</returns>
    Task<IEnumerable<Holiday>> GetHolidaysByDateRangeAsync(
        DateTime startDate, 
        DateTime endDate, 
        string country = "JP");

    /// <summary>
    /// 指定日が祝日かどうかを判定
    /// </summary>
    /// <param name="date">判定する日付</param>
    /// <param name="country">国コード（省略時は"JP"）</param>
    /// <returns>祝日の場合はその祝日情報、そうでない場合はnull</returns>
    Task<Holiday?> IsHolidayAsync(DateTime date, string country = "JP");

    /// <summary>
    /// カスタム祝日を取得
    /// </summary>
    /// <returns>カスタム祝日のコレクション</returns>
    Task<IEnumerable<Holiday>> GetCustomHolidaysAsync();

    /// <summary>
    /// 振替休日を含む祝日を取得
    /// </summary>
    /// <param name="year">年</param>
    /// <param name="country">国コード（省略時は"JP"）</param>
    /// <returns>振替休日を含む祝日のコレクション</returns>
    Task<IEnumerable<Holiday>> GetHolidaysWithSubstitutesAsync(int year, string country = "JP");

    /// <summary>
    /// 祝日データを一括更新
    /// </summary>
    /// <param name="holidays">更新する祝日のコレクション</param>
    /// <param name="year">対象年</param>
    /// <param name="country">国コード</param>
    Task BulkUpdateHolidaysAsync(IEnumerable<Holiday> holidays, int year, string country);

    /// <summary>
    /// 古い祝日データを削除
    /// </summary>
    /// <param name="beforeDate">この日付より前の祝日を削除</param>
    Task RemoveOldHolidaysAsync(DateTime beforeDate);

    /// <summary>
    /// 祝日データが存在するかチェック
    /// </summary>
    /// <param name="year">年</param>
    /// <param name="country">国コード（省略時は"JP"）</param>
    /// <returns>データが存在する場合はtrue</returns>
    Task<bool> HasHolidayDataAsync(int year, string country = "JP");
}