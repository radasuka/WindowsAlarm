using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WindowsAlarmApp.Core.Models;

namespace WindowsAlarm.Infrastructure.Data.Configurations;

/// <summary>
/// AlarmConfigエンティティの設定
/// </summary>
public class AlarmConfigConfiguration : IEntityTypeConfiguration<AlarmConfig>
{
    public void Configure(EntityTypeBuilder<AlarmConfig> builder)
    {
        // テーブル名
        builder.ToTable("AlarmConfigs");

        // プライマリキー
        builder.HasKey(a => a.Id);

        // プロパティ設定
        builder.Property(a => a.Id)
            .ValueGeneratedOnAdd();

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Time)
            .IsRequired()
            .HasConversion(
                timeSpan => timeSpan.Ticks,
                ticks => new TimeSpan(ticks));

        builder.Property(a => a.SoundFile)
            .HasMaxLength(500);

        builder.Property(a => a.IsEnabled)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(a => a.SkipHolidays)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(a => a.EnableWakeFromSleep)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(a => a.SnoozeMinutes)
            .IsRequired()
            .HasDefaultValue(5);

        builder.Property(a => a.MaxSnoozeCount)
            .IsRequired()
            .HasDefaultValue(3);

        builder.Property(a => a.WakeMode)
            .IsRequired()
            .HasDefaultValue(WakeUpMode.AwakeOnly)
            .HasConversion<string>();

        builder.Property(a => a.Volume)
            .IsRequired()
            .HasDefaultValue(50);

        builder.Property(a => a.FadeInSeconds)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .IsRequired();

        builder.Property(a => a.LastExecutedAt);

        // インデックス
        builder.HasIndex(a => a.IsEnabled);
        builder.HasIndex(a => a.Time);
        builder.HasIndex(a => a.CreatedAt);

        // リレーション
        builder.HasOne(a => a.RepeatPattern)
            .WithOne()
            .HasForeignKey<RepeatPattern>(rp => rp.AlarmConfigId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}