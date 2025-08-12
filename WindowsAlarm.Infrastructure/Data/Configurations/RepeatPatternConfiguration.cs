using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WindowsAlarmApp.Core.Models;
using System.Text.Json;

namespace WindowsAlarm.Infrastructure.Data.Configurations;

/// <summary>
/// RepeatPatternエンティティの設定
/// </summary>
public class RepeatPatternConfiguration : IEntityTypeConfiguration<RepeatPattern>
{
    public void Configure(EntityTypeBuilder<RepeatPattern> builder)
    {
        // テーブル名
        builder.ToTable("RepeatPatterns");

        // プライマリキー
        builder.HasKey(rp => rp.Id);

        // プロパティ設定
        builder.Property(rp => rp.Id)
            .ValueGeneratedOnAdd();

        builder.Property(rp => rp.Type)
            .IsRequired()
            .HasConversion<string>();

        // SelectedDaysをJSON文字列として保存
        builder.Property(rp => rp.SelectedDays)
            .HasConversion(
                list => JsonSerializer.Serialize(list, (JsonSerializerOptions?)null),
                json => JsonSerializer.Deserialize<List<DayOfWeek>>(json, (JsonSerializerOptions?)null) ?? new List<DayOfWeek>())
            .HasColumnType("TEXT");

        builder.Property(rp => rp.StartDate)
            .HasColumnType("DATE");

        builder.Property(rp => rp.EndDate)
            .HasColumnType("DATE");

        builder.Property(rp => rp.IntervalDays)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(rp => rp.AlarmConfigId)
            .IsRequired();

        // インデックス
        builder.HasIndex(rp => rp.Type);
        builder.HasIndex(rp => rp.AlarmConfigId)
            .IsUnique();
        builder.HasIndex(rp => rp.StartDate);
        builder.HasIndex(rp => rp.EndDate);

        // 制約
        builder.HasCheckConstraint("CK_RepeatPattern_IntervalDays", "IntervalDays > 0");
        builder.HasCheckConstraint("CK_RepeatPattern_DateRange", "StartDate IS NULL OR EndDate IS NULL OR StartDate <= EndDate");
    }
}