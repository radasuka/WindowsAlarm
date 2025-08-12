using Reactive.Bindings;
using Reactive.Bindings.Extensions;
using System.ComponentModel;
using System.Reactive.Disposables;
using WindowsAlarmApp.Core.Models;

namespace WindowsAlarmApp.ViewModels;

/// <summary>
/// アラーム項目ViewModel
/// </summary>
public class AlarmItemViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly CompositeDisposable _disposables = new();

    public AlarmItemViewModel(AlarmConfig alarm)
    {
        Id = alarm.Id;
        Name = new ReactivePropertySlim<string>(alarm.Name).AddTo(_disposables);
        Time = new ReactivePropertySlim<TimeSpan>(alarm.Time).AddTo(_disposables);
        IsEnabled = new ReactivePropertySlim<bool>(alarm.IsEnabled).AddTo(_disposables);
        SkipHolidays = new ReactivePropertySlim<bool>(alarm.SkipHolidays).AddTo(_disposables);
        RepeatTypeText = new ReactivePropertySlim<string>(GetRepeatTypeText(alarm.RepeatPattern?.Type ?? RepeatType.Once)).AddTo(_disposables);
        NextAlarmTime = new ReactivePropertySlim<DateTime?>(alarm.GetNextAlarmTime()).AddTo(_disposables);

        // プロパティ変更時の処理
        Time.Subscribe(_ => OnPropertyChanged(nameof(TimeText))).AddTo(_disposables);
        NextAlarmTime.Subscribe(_ => OnPropertyChanged(nameof(NextAlarmTimeText))).AddTo(_disposables);
    }

    #region Properties

    /// <summary>
    /// アラームID
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// アラーム名
    /// </summary>
    public ReactivePropertySlim<string> Name { get; }

    /// <summary>
    /// アラーム時刻
    /// </summary>
    public ReactivePropertySlim<TimeSpan> Time { get; }

    /// <summary>
    /// 有効フラグ
    /// </summary>
    public ReactivePropertySlim<bool> IsEnabled { get; }

    /// <summary>
    /// 祝日スキップフラグ
    /// </summary>
    public ReactivePropertySlim<bool> SkipHolidays { get; }

    /// <summary>
    /// 繰り返しタイプテキスト
    /// </summary>
    public ReactivePropertySlim<string> RepeatTypeText { get; }

    /// <summary>
    /// 次回アラーム時刻
    /// </summary>
    public ReactivePropertySlim<DateTime?> NextAlarmTime { get; }

    /// <summary>
    /// 表示用時刻テキスト
    /// </summary>
    public string TimeText => Time.Value.ToString(@"hh\:mm");

    /// <summary>
    /// 次回アラーム時刻テキスト
    /// </summary>
    public string NextAlarmTimeText
    {
        get
        {
            if (!NextAlarmTime.Value.HasValue)
                return "未設定";

            var nextTime = NextAlarmTime.Value.Value;
            var now = DateTime.Now;

            if (nextTime.Date == now.Date)
                return $"今日 {nextTime:HH:mm}";
            else if (nextTime.Date == now.Date.AddDays(1))
                return $"明日 {nextTime:HH:mm}";
            else
                return nextTime.ToString("M/d HH:mm");
        }
    }

    /// <summary>
    /// 状態テキスト
    /// </summary>
    public string StatusText => IsEnabled.Value ? "有効" : "無効";

    /// <summary>
    /// 状態色（バインディング用）
    /// </summary>
    public string StatusColor => IsEnabled.Value ? "#4CAF50" : "#757575";

    #endregion

    #region Private Methods

    /// <summary>
    /// 繰り返しタイプをテキストに変換
    /// </summary>
    private static string GetRepeatTypeText(RepeatType type)
    {
        return type switch
        {
            RepeatType.Once => "一回のみ",
            RepeatType.Daily => "毎日",
            RepeatType.Weekdays => "平日",
            RepeatType.Weekends => "週末",
            RepeatType.Custom => "カスタム",
            _ => "不明"
        };
    }

    #endregion

    #region INotifyPropertyChanged

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    #endregion

    #region IDisposable

    public void Dispose()
    {
        _disposables.Dispose();
    }

    #endregion
}