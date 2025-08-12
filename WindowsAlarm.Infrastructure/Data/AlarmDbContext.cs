using Microsoft.EntityFrameworkCore;
using WindowsAlarmApp.Core.Models;
using WindowsAlarm.Infrastructure.Data.Configurations;

namespace WindowsAlarm.Infrastructure.Data;

/// <summary>
/// アラームアプリケーション用DbContext
/// </summary>
public class AlarmDbContext : DbContext
{
    public AlarmDbContext(DbContextOptions<AlarmDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// アラーム設定
    /// </summary>
    public DbSet<AlarmConfig> AlarmConfigs { get; set; }

    /// <summary>
    /// 祝日
    /// </summary>
    public DbSet<Holiday> Holidays { get; set; }

    /// <summary>
    /// 繰り返しパターン
    /// </summary>
    public DbSet<RepeatPattern> RepeatPatterns { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // エンティティ設定を適用
        modelBuilder.ApplyConfiguration(new AlarmConfigConfiguration());
        modelBuilder.ApplyConfiguration(new HolidayConfiguration());
        modelBuilder.ApplyConfiguration(new RepeatPatternConfiguration());
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // デザイン時のための設定（マイグレーション時に使用）
        if (!optionsBuilder.IsConfigured)
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dbPath = Path.Combine(appDataPath, "WindowsAlarm", "alarm.db");
            
            // フォルダが存在しない場合は作成
            var directory = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }

    /// <summary>
    /// エンティティの変更追跡時に呼び出される
    /// </summary>
    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    /// <summary>
    /// エンティティの変更追跡時に呼び出される（非同期版）
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 作成日時・更新日時を自動設定
    /// </summary>
    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            var now = DateTime.Now;

            if (entry.State == EntityState.Added)
            {
                // CreatedAtプロパティが存在する場合は設定
                var createdAtProperty = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "CreatedAt");
                if (createdAtProperty != null)
                {
                    createdAtProperty.CurrentValue = now;
                }
            }

            // UpdatedAtプロパティが存在する場合は常に更新
            var updatedAtProperty = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "UpdatedAt");
            if (updatedAtProperty != null)
            {
                updatedAtProperty.CurrentValue = now;
            }
        }
    }
}