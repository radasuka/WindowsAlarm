using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WindowsAlarmApp.Core.Models;

namespace WindowsAlarm.Infrastructure.Data.Configurations;

/// <summary>
/// Holidayエンティティの設定
/// </summary>
public class HolidayConfiguration : IEntityTypeConfiguration<Holiday>
{
    public void Configure(EntityTypeBuilder<Holiday> builder)
    {
        // テーブル名
        builder.ToTable("Holidays");

        // プライマリキー
        builder.HasKey(h => h.Id);

        // プロパティ設定
        builder.Property(h => h.Id)
            .ValueGeneratedOnAdd();

        builder.Property(h => h.Date)
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(h => h.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(h => h.Country)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("JP");

        builder.Property(h => h.Type)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(h => h.IsCustom)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(h => h.Description)
            .HasMaxLength(500);

        builder.Property(h => h.CreatedAt)
            .IsRequired();

        builder.Property(h => h.UpdatedAt)
            .IsRequired();

        // インデックス
        builder.HasIndex(h => h.Date);
        builder.HasIndex(h => h.Country);
        builder.HasIndex(h => new { h.Date, h.Country })
            .IsUnique()
            .HasDatabaseName("IX_Holidays_Date_Country");
        builder.HasIndex(h => h.IsCustom);
        builder.HasIndex(h => h.Type);

        // 制約
        builder.HasCheckConstraint("CK_Holiday_Country_Length", "LENGTH(Country) = 2 OR LENGTH(Country) = 3");
    }
}