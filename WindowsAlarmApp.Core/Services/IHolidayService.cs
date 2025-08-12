using WindowsAlarmApp.Core.Models;

namespace WindowsAlarmApp.Core.Services;

/// <summary>
/// 祝日サービスインターフェース
/// </summary>
public interface IHolidayService
{
    /// <summary>
    /// 祝日データを取得（内閣府APIから）
    /// </summary>
    /// <param name="year">年（省略時は現在年）</param>
    /// <returns>取得成功の可否</returns>
    Task<bool> FetchHolidaysAsync(int? year = null);

    /// <summary>
    /// 祝日データを更新
    /// </summary>
    /// <param name="forceUpdate">強制更新フラグ</param>
    /// <returns>更新成功の可否</returns>
    Task<bool> UpdateHolidaysAsync(bool forceUpdate = false);

    /// <summary>
    /// 指定年の祝日を取得
    /// </summary>
    /// <param name="year">年</param>
    /// <returns>祝日のコレクション</returns>
    Task<IEnumerable<Holiday>> GetHolidaysByYearAsync(int year);

    /// <summary>
    /// 指定期間の祝日を取得
    /// </summary>
    /// <param name="startDate">開始日</param>
    /// <param name="endDate">終了日</param>
    /// <returns>祝日のコレクション</returns>
    Task<IEnumerable<Holiday>> GetHolidaysByDateRangeAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// 指定日が祝日かどうかを判定
    /// </summary>
    /// <param name="date">判定する日付</param>
    /// <returns>祝日の場合はtrue</returns>
    Task<bool> IsHolidayAsync(DateTime date);

    /// <summary>
    /// 指定日が祝日かどうかを判定（祝日情報付き）
    /// </summary>
    /// <param name="date">判定する日付</param>
    /// <returns>祝日情報（祝日でない場合はnull）</returns>
    Task<Holiday?> GetHolidayAsync(DateTime date);

    /// <summary>
    /// カスタム祝日を追加
    /// </summary>
    /// <param name="holiday">追加する祝日</param>
    /// <returns>追加された祝日</returns>
    Task<Holiday> AddCustomHolidayAsync(Holiday holiday);

    /// <summary>
    /// カスタム祝日を削除
    /// </summary>
    /// <param name="holidayId">祝日ID</param>
    Task RemoveCustomHolidayAsync(int holidayId);

    /// <summary>
    /// カスタム祝日を取得
    /// </summary>
    /// <returns>カスタム祝日のコレクション</returns>
    Task<IEnumerable<Holiday>> GetCustomHolidaysAsync();

    /// <summary>
    /// 振替休日を計算
    /// </summary>
    /// <param name="year">年</param>
    /// <returns>振替休日のコレクション</returns>
    Task<IEnumerable<Holiday>> CalculateSubstituteHolidaysAsync(int year);

    /// <summary>
    /// 祝日データをエクスポート
    /// </summary>
    /// <param name="year">年</param>
    /// <param name="filePath">エクスポート先ファイルパス</param>
    Task ExportHolidaysAsync(int year, string filePath);

    /// <summary>
    /// 祝日データをインポート
    /// </summary>
    /// <param name="filePath">インポート元ファイルパス</param>
    /// <returns>インポート件数</returns>
    Task<int> ImportHolidaysAsync(string filePath);

    /// <summary>
    /// 祝日データの最終更新日時を取得
    /// </summary>
    /// <returns>最終更新日時</returns>
    Task<DateTime?> GetLastUpdateDateAsync();

    /// <summary>
    /// 祝日データが最新かどうかをチェック
    /// </summary>
    /// <returns>最新の場合はtrue</returns>
    Task<bool> IsHolidayDataCurrentAsync();
}