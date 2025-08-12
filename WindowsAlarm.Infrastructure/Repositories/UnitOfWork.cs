using Microsoft.EntityFrameworkCore.Storage;
using WindowsAlarmApp.Core.Repositories;
using WindowsAlarm.Infrastructure.Data;

namespace WindowsAlarm.Infrastructure.Repositories;

/// <summary>
/// Unit of Work実装
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AlarmDbContext _context;
    private IDbContextTransaction? _transaction;
    private bool _disposed;

    private IAlarmRepository? _alarms;
    private IHolidayRepository? _holidays;

    public UnitOfWork(AlarmDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public IAlarmRepository Alarms
    {
        get { return _alarms ??= new AlarmRepository(_context); }
    }

    public IHolidayRepository Holidays
    {
        get { return _holidays ??= new HolidayRepository(_context); }
    }

    public async Task<int> SaveChangesAsync()
    {
        try
        {
            return await _context.SaveChangesAsync();
        }
        catch (Exception)
        {
            // ロールバックが必要な場合は、呼び出し元でトランザクションを管理
            throw;
        }
    }

    public async Task BeginTransactionAsync()
    {
        if (_transaction != null)
        {
            throw new InvalidOperationException("トランザクションは既に開始されています。");
        }

        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("トランザクションが開始されていません。");
        }

        try
        {
            await _context.SaveChangesAsync();
            await _transaction.CommitAsync();
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("トランザクションが開始されていません。");
        }

        try
        {
            await _transaction.RollbackAsync();
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public bool HasChanges()
    {
        return _context.ChangeTracker.HasChanges();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            // トランザクションが残っている場合はロールバック
            if (_transaction != null)
            {
                _transaction.Rollback();
                _transaction.Dispose();
            }

            _context.Dispose();
            _disposed = true;
        }
    }
}