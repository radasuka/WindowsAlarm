using System.Collections.ObjectModel;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using Reactive.Bindings;
using WindowsAlarmApp.Core.Repositories;
using WindowsAlarmApp.Core.Models;

namespace WindowsAlarmApp.ViewModels;

public class AlarmEditViewModel : BindableBase, INavigationAware
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRegionManager _regionManager;
    
    private AlarmConfig? _currentAlarm;

    public ReactivePropertySlim<string> Name { get; private set; }
    public ReactivePropertySlim<TimeSpan> Time { get; private set; }
    public ReactivePropertySlim<int> Hours { get; private set; }
    public ReactivePropertySlim<int> Minutes { get; private set; }
    public ReactivePropertySlim<bool> IsEnabled { get; private set; }
    public ReactivePropertySlim<bool> SkipHolidays { get; private set; }
    
    // 繰り返し設定
    public ReactivePropertySlim<bool> IsRepeatEnabled { get; private set; }
    public ReactivePropertySlim<bool> Monday { get; private set; }
    public ReactivePropertySlim<bool> Tuesday { get; private set; }
    public ReactivePropertySlim<bool> Wednesday { get; private set; }
    public ReactivePropertySlim<bool> Thursday { get; private set; }
    public ReactivePropertySlim<bool> Friday { get; private set; }
    public ReactivePropertySlim<bool> Saturday { get; private set; }
    public ReactivePropertySlim<bool> Sunday { get; private set; }

    public ReactivePropertySlim<bool> IsSaving { get; private set; }
    
    public DelegateCommand SaveCommand { get; private set; }
    public DelegateCommand CancelCommand { get; private set; }

    public AlarmEditViewModel(IUnitOfWork unitOfWork, IRegionManager regionManager)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _regionManager = regionManager ?? throw new ArgumentNullException(nameof(regionManager));

        InitializeProperties();
        InitializeCommands();
    }

    private void InitializeProperties()
    {
        Name = new ReactivePropertySlim<string>("新しいアラーム");
        Time = new ReactivePropertySlim<TimeSpan>(DateTime.Now.TimeOfDay);
        Hours = new ReactivePropertySlim<int>(DateTime.Now.Hour);
        Minutes = new ReactivePropertySlim<int>(DateTime.Now.Minute);
        IsEnabled = new ReactivePropertySlim<bool>(true);
        SkipHolidays = new ReactivePropertySlim<bool>(true);
        
        IsRepeatEnabled = new ReactivePropertySlim<bool>(false);
        Monday = new ReactivePropertySlim<bool>(false);
        Tuesday = new ReactivePropertySlim<bool>(false);
        Wednesday = new ReactivePropertySlim<bool>(false);
        Thursday = new ReactivePropertySlim<bool>(false);
        Friday = new ReactivePropertySlim<bool>(false);
        Saturday = new ReactivePropertySlim<bool>(false);
        Sunday = new ReactivePropertySlim<bool>(false);

        IsSaving = new ReactivePropertySlim<bool>(false);
        
        // Hours/Minutesの変更をTimeに反映
        Hours.Subscribe(h => Time.Value = new TimeSpan(h, Minutes.Value, 0));
        Minutes.Subscribe(m => Time.Value = new TimeSpan(Hours.Value, m, 0));
    }

    private void InitializeCommands()
    {
        SaveCommand = new DelegateCommand(async () => await SaveAlarmAsync(), CanSave);
        CancelCommand = new DelegateCommand(Cancel);
        
        // 入力値の変更を監視してコマンドの実行可能性を更新
        Name.Subscribe(_ => SaveCommand.RaiseCanExecuteChanged());
    }

    private bool CanSave()
    {
        return !string.IsNullOrWhiteSpace(Name.Value) && !IsSaving.Value;
    }

    private async Task SaveAlarmAsync()
    {
        if (IsSaving.Value) return;

        try
        {
            IsSaving.Value = true;

            var alarm = _currentAlarm ?? new AlarmConfig();
            
            alarm.Name = Name.Value;
            alarm.Time = Time.Value;
            alarm.IsEnabled = IsEnabled.Value;
            alarm.SkipHolidays = SkipHolidays.Value;

            System.Diagnostics.Debug.WriteLine($"保存中のアラーム: Name={alarm.Name}, Time={alarm.Time}, IsEnabled={alarm.IsEnabled}");

            // 繰り返し設定
            if (IsRepeatEnabled.Value)
            {
                alarm.RepeatPattern = new RepeatPattern
                {
                    Type = RepeatType.Custom,
                    SelectedDays = GetSelectedDaysOfWeek()
                };
                System.Diagnostics.Debug.WriteLine($"繰り返し設定: {string.Join(",", alarm.RepeatPattern.SelectedDays)}");
            }
            else
            {
                alarm.RepeatPattern = null;
                System.Diagnostics.Debug.WriteLine("繰り返し設定: なし");
            }

            if (_currentAlarm == null)
            {
                System.Diagnostics.Debug.WriteLine("新規アラームを追加");
                await _unitOfWork.Alarms.AddAsync(alarm);
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"既存アラーム(ID={_currentAlarm.Id})を更新");
                _unitOfWork.Alarms.Update(alarm);
            }

            System.Diagnostics.Debug.WriteLine("SaveChangesAsync開始");
            await _unitOfWork.SaveChangesAsync();
            System.Diagnostics.Debug.WriteLine("SaveChangesAsync完了");
            
            // アラーム一覧に戻る
            _regionManager.RequestNavigate("MainContentRegion", "AlarmList");
        }
        catch (Exception ex)
        {
            // TODO: エラーハンドリング
            System.Diagnostics.Debug.WriteLine($"アラーム保存エラー: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"スタックトレース: {ex.StackTrace}");
        }
        finally
        {
            IsSaving.Value = false;
        }
    }

    private List<DayOfWeek> GetSelectedDaysOfWeek()
    {
        var days = new List<DayOfWeek>();
        
        if (Monday.Value) days.Add(DayOfWeek.Monday);
        if (Tuesday.Value) days.Add(DayOfWeek.Tuesday);
        if (Wednesday.Value) days.Add(DayOfWeek.Wednesday);
        if (Thursday.Value) days.Add(DayOfWeek.Thursday);
        if (Friday.Value) days.Add(DayOfWeek.Friday);
        if (Saturday.Value) days.Add(DayOfWeek.Saturday);
        if (Sunday.Value) days.Add(DayOfWeek.Sunday);

        return days;
    }

    private void SetSelectedDaysOfWeek(List<DayOfWeek> days)
    {
        Monday.Value = days.Contains(DayOfWeek.Monday);
        Tuesday.Value = days.Contains(DayOfWeek.Tuesday);
        Wednesday.Value = days.Contains(DayOfWeek.Wednesday);
        Thursday.Value = days.Contains(DayOfWeek.Thursday);
        Friday.Value = days.Contains(DayOfWeek.Friday);
        Saturday.Value = days.Contains(DayOfWeek.Saturday);
        Sunday.Value = days.Contains(DayOfWeek.Sunday);
    }

    private void Cancel()
    {
        _regionManager.RequestNavigate("MainContentRegion", "AlarmList");
    }

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        // パラメータからアラームIDを取得（編集の場合）
        if (navigationContext.Parameters.TryGetValue("AlarmId", out int alarmId) && alarmId > 0)
        {
            LoadAlarm(alarmId);
        }
        else
        {
            // 新規作成の場合は初期値をセット
            ResetToDefault();
        }
    }

    private async void LoadAlarm(int alarmId)
    {
        try
        {
            _currentAlarm = await _unitOfWork.Alarms.GetByIdAsync(alarmId);
            if (_currentAlarm != null)
            {
                Name.Value = _currentAlarm.Name;
                Time.Value = _currentAlarm.Time;
                Hours.Value = _currentAlarm.Time.Hours;
                Minutes.Value = _currentAlarm.Time.Minutes;
                IsEnabled.Value = _currentAlarm.IsEnabled;
                SkipHolidays.Value = _currentAlarm.SkipHolidays;

                if (_currentAlarm.RepeatPattern != null)
                {
                    IsRepeatEnabled.Value = true;
                    SetSelectedDaysOfWeek(_currentAlarm.RepeatPattern.SelectedDays);
                }
                else
                {
                    IsRepeatEnabled.Value = false;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"アラーム読み込みエラー: {ex.Message}");
        }
    }

    private void ResetToDefault()
    {
        _currentAlarm = null;
        Name.Value = "新しいアラーム";
        Time.Value = DateTime.Now.TimeOfDay;
        Hours.Value = DateTime.Now.Hour;
        Minutes.Value = DateTime.Now.Minute;
        IsEnabled.Value = true;
        SkipHolidays.Value = true;
        IsRepeatEnabled.Value = false;
        
        Monday.Value = false;
        Tuesday.Value = false;
        Wednesday.Value = false;
        Thursday.Value = false;
        Friday.Value = false;
        Saturday.Value = false;
        Sunday.Value = false;
    }

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
        // 必要に応じて後処理
    }
}