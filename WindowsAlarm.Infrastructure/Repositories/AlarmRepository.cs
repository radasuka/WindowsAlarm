using Microsoft.EntityFrameworkCore;
using WindowsAlarmApp.Core.Models;
using WindowsAlarmApp.Core.Repositories;
using WindowsAlarm.Infrastructure.Data;

namespace WindowsAlarm.Infrastructure.Repositories;

/// <summary>
/// アラーム設定リポジトリ実装
/// </summary>
public class AlarmRepository : Repository<AlarmConfig>, IAlarmRepository
{
    public AlarmRepository(AlarmDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<AlarmConfig>> GetEnabledAlarmsAsync()
    {
        return await _dbSet
            .Include(a => a.RepeatPattern)
            .Where(a => a.IsEnabled)
            .OrderBy(a => a.Time)
            .ToListAsync();
    }

    public async Task<IEnumerable<AlarmConfig>> GetAlarmsForTimeAsync(TimeSpan time)
    {
        return await _dbSet
            .Include(a => a.RepeatPattern)
            .Where(a => a.IsEnabled && a.Time == time)
            .ToListAsync();
    }

    public async Task<IEnumerable<(AlarmConfig alarm, DateTime? nextTime)>> GetUpcomingAlarmsAsync(
        int count = 5, 
        IEnumerable<Holiday>? holidays = null)
    {
        var enabledAlarms = await GetEnabledAlarmsAsync();
        var upcomingAlarms = new List<(AlarmConfig alarm, DateTime? nextTime)>();

        foreach (var alarm in enabledAlarms)
        {
            var nextTime = alarm.GetNextAlarmTime(holidays: holidays);
            if (nextTime.HasValue)
            {
                upcomingAlarms.Add((alarm, nextTime));
            }
        }

        return upcomingAlarms
            .OrderBy(x => x.nextTime)
            .Take(count)
            .ToList();
    }

    public async Task<AlarmConfig?> GetAlarmWithRepeatPatternAsync(int alarmId)
    {
        return await _dbSet
            .Include(a => a.RepeatPattern)
            .FirstOrDefaultAsync(a => a.Id == alarmId);
    }

    public async Task RecordExecutionAsync(int alarmId, DateTime executedAt)
    {
        var alarm = await _dbSet.FindAsync(alarmId);
        if (alarm != null)
        {
            alarm.LastExecutedAt = executedAt;
            alarm.UpdatedAt = DateTime.Now;
            _dbSet.Update(alarm);
        }
    }

    public async Task ToggleAlarmAsync(int alarmId, bool isEnabled)
    {
        var alarm = await _dbSet.FindAsync(alarmId);
        if (alarm != null)
        {
            alarm.IsEnabled = isEnabled;
            alarm.UpdatedAt = DateTime.Now;
            _dbSet.Update(alarm);
        }
    }

    public async Task UpdateHolidaySkipAsync(int alarmId, bool skipHolidays)
    {
        var alarm = await _dbSet.FindAsync(alarmId);
        if (alarm != null)
        {
            alarm.SkipHolidays = skipHolidays;
            alarm.UpdatedAt = DateTime.Now;
            _dbSet.Update(alarm);
        }
    }

    public override async Task<AlarmConfig?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(a => a.RepeatPattern)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public override async Task<IEnumerable<AlarmConfig>> GetAllAsync()
    {
        return await _dbSet
            .Include(a => a.RepeatPattern)
            .OrderBy(a => a.Time)
            .ToListAsync();
    }
}