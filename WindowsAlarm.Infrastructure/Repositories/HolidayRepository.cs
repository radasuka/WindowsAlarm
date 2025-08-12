using Microsoft.EntityFrameworkCore;
using WindowsAlarmApp.Core.Models;
using WindowsAlarmApp.Core.Repositories;
using WindowsAlarm.Infrastructure.Data;

namespace WindowsAlarm.Infrastructure.Repositories;

/// <summary>
/// 祝日リポジトリ実装
/// </summary>
public class HolidayRepository : Repository<Holiday>, IHolidayRepository
{
    public HolidayRepository(AlarmDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Holiday>> GetHolidaysByYearAsync(int year, string country = "JP")
    {
        var startDate = new DateTime(year, 1, 1);
        var endDate = new DateTime(year, 12, 31);

        return await _dbSet
            .Where(h => h.Country == country && h.Date >= startDate && h.Date <= endDate)
            .OrderBy(h => h.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Holiday>> GetHolidaysByDateRangeAsync(
        DateTime startDate, 
        DateTime endDate, 
        string country = "JP")
    {
        return await _dbSet
            .Where(h => h.Country == country && h.Date >= startDate.Date && h.Date <= endDate.Date)
            .OrderBy(h => h.Date)
            .ToListAsync();
    }

    public async Task<Holiday?> IsHolidayAsync(DateTime date, string country = "JP")
    {
        return await _dbSet
            .FirstOrDefaultAsync(h => h.Country == country && h.Date.Date == date.Date);
    }

    public async Task<IEnumerable<Holiday>> GetCustomHolidaysAsync()
    {
        return await _dbSet
            .Where(h => h.IsCustom)
            .OrderBy(h => h.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Holiday>> GetHolidaysWithSubstitutesAsync(int year, string country = "JP")
    {
        var holidays = await GetHolidaysByYearAsync(year, country);
        var allHolidays = holidays.ToList();

        // 振替休日を計算して追加
        foreach (var holiday in holidays)
        {
            var substituteDate = holiday.CalculateSubstituteHoliday();
            if (substituteDate.HasValue)
            {
                // 既に祝日として登録されていないかチェック
                if (!allHolidays.Any(h => h.Date.Date == substituteDate.Value.Date))
                {
                    var substituteHoliday = new Holiday
                    {
                        Date = substituteDate.Value,
                        Name = $"{holiday.Name} 振替休日",
                        Country = country,
                        Type = HolidayType.Substitute,
                        IsCustom = false,
                        Description = $"{holiday.Name}の振替休日"
                    };
                    allHolidays.Add(substituteHoliday);
                }
            }
        }

        return allHolidays.OrderBy(h => h.Date);
    }

    public async Task BulkUpdateHolidaysAsync(IEnumerable<Holiday> holidays, int year, string country)
    {
        // 既存の祝日（カスタム以外）を削除
        var existingHolidays = await _dbSet
            .Where(h => h.Country == country && h.Year == year && !h.IsCustom)
            .ToListAsync();

        _dbSet.RemoveRange(existingHolidays);

        // 新しい祝日を追加
        await _dbSet.AddRangeAsync(holidays);
    }

    public async Task RemoveOldHolidaysAsync(DateTime beforeDate)
    {
        var oldHolidays = await _dbSet
            .Where(h => h.Date < beforeDate.Date && !h.IsCustom)
            .ToListAsync();

        _dbSet.RemoveRange(oldHolidays);
    }

    public async Task<bool> HasHolidayDataAsync(int year, string country = "JP")
    {
        var startDate = new DateTime(year, 1, 1);
        var endDate = new DateTime(year, 12, 31);

        return await _dbSet
            .AnyAsync(h => h.Country == country && h.Date >= startDate && h.Date <= endDate && !h.IsCustom);
    }
}