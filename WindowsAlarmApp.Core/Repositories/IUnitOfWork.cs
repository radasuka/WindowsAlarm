namespace WindowsAlarmApp.Core.Repositories;

/// <summary>
/// Unit of Workパターンインターフェース
/// トランザクション管理を担当
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// アラーム設定リポジトリ
    /// </summary>
    IAlarmRepository Alarms { get; }

    /// <summary>
    /// 祝日リポジトリ
    /// </summary>
    IHolidayRepository Holidays { get; }

    /// <summary>
    /// 変更を保存
    /// </summary>
    /// <returns>保存した件数</returns>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// トランザクションを開始
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// トランザクションをコミット
    /// </summary>
    Task CommitTransactionAsync();

    /// <summary>
    /// トランザクションをロールバック
    /// </summary>
    Task RollbackTransactionAsync();

    /// <summary>
    /// 変更があるかどうかを確認
    /// </summary>
    /// <returns>変更がある場合はtrue</returns>
    bool HasChanges();
}