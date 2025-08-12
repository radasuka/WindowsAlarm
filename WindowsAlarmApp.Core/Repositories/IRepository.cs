using System.Linq.Expressions;

namespace WindowsAlarmApp.Core.Repositories;

/// <summary>
/// 汎用リポジトリインターフェース
/// </summary>
/// <typeparam name="T">エンティティ型</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// IDでエンティティを取得
    /// </summary>
    /// <param name="id">エンティティID</param>
    /// <returns>エンティティ</returns>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// すべてのエンティティを取得
    /// </summary>
    /// <returns>エンティティのコレクション</returns>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// 条件に一致するエンティティを検索
    /// </summary>
    /// <param name="predicate">検索条件</param>
    /// <returns>一致するエンティティのコレクション</returns>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// 条件に一致する単一のエンティティを取得
    /// </summary>
    /// <param name="predicate">検索条件</param>
    /// <returns>エンティティ</returns>
    Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// エンティティを追加
    /// </summary>
    /// <param name="entity">追加するエンティティ</param>
    Task AddAsync(T entity);

    /// <summary>
    /// 複数のエンティティを追加
    /// </summary>
    /// <param name="entities">追加するエンティティのコレクション</param>
    Task AddRangeAsync(IEnumerable<T> entities);

    /// <summary>
    /// エンティティを更新
    /// </summary>
    /// <param name="entity">更新するエンティティ</param>
    void Update(T entity);

    /// <summary>
    /// エンティティを削除
    /// </summary>
    /// <param name="entity">削除するエンティティ</param>
    void Remove(T entity);

    /// <summary>
    /// 複数のエンティティを削除
    /// </summary>
    /// <param name="entities">削除するエンティティのコレクション</param>
    void RemoveRange(IEnumerable<T> entities);

    /// <summary>
    /// 条件に一致するエンティティが存在するか確認
    /// </summary>
    /// <param name="predicate">検索条件</param>
    /// <returns>存在する場合はtrue</returns>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// エンティティ数を取得
    /// </summary>
    /// <returns>エンティティ数</returns>
    Task<int> CountAsync();

    /// <summary>
    /// 条件に一致するエンティティ数を取得
    /// </summary>
    /// <param name="predicate">検索条件</param>
    /// <returns>一致するエンティティ数</returns>
    Task<int> CountAsync(Expression<Func<T, bool>> predicate);
}