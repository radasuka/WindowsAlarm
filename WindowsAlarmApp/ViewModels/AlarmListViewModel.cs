using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using Reactive.Bindings;
using Reactive.Bindings.Extensions;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using WindowsAlarmApp.Core.Models;
using WindowsAlarmApp.Core.Repositories;

namespace WindowsAlarmApp.ViewModels;

/// <summary>
/// アラーム一覧ViewModel
/// </summary>
public class AlarmListViewModel : BindableBase, INavigationAware, IDisposable
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRegionManager _regionManager;
    private readonly CompositeDisposable _disposables = new();

    public AlarmListViewModel(IUnitOfWork unitOfWork, IRegionManager regionManager)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _regionManager = regionManager ?? throw new ArgumentNullException(nameof(regionManager));
        InitializeCommands();
        InitializeProperties();
    }

    #region Properties

    /// <summary>
    /// アラーム一覧
    /// </summary>
    public ObservableCollection<AlarmItemViewModel> Alarms { get; } = new();

    /// <summary>
    /// 読み込み中フラグ
    /// </summary>
    public ReactivePropertySlim<bool> IsLoading { get; private set; }

    /// <summary>
    /// 選択されたアラーム
    /// </summary>
    public ReactivePropertySlim<AlarmItemViewModel?> SelectedAlarm { get; private set; }

    /// <summary>
    /// アラームが存在するか
    /// </summary>
    public ReadOnlyReactivePropertySlim<bool> HasAlarms { get; private set; }

    /// <summary>
    /// 次回アラーム情報
    /// </summary>
    public ReactivePropertySlim<string> NextAlarmText { get; private set; }

    #endregion

    #region Commands

    /// <summary>
    /// アラーム追加コマンド
    /// </summary>
    public ReactiveCommand AddAlarmCommand { get; private set; }
    public ReactiveCommand<AlarmItemViewModel> EditAlarmCommand { get; private set; }

    /// <summary>
    /// アラーム削除コマンド
    /// </summary>
    public ReactiveCommand<AlarmItemViewModel> DeleteAlarmCommand { get; private set; }

    /// <summary>
    /// アラーム有効/無効切り替えコマンド
    /// </summary>
    public ReactiveCommand<AlarmItemViewModel> ToggleAlarmCommand { get; private set; }

    /// <summary>
    /// 更新コマンド
    /// </summary>
    public ReactiveCommand RefreshCommand { get; private set; }

    #endregion

    #region Initialization

    private void InitializeProperties()
    {
        IsLoading = new ReactivePropertySlim<bool>(false).AddTo(_disposables);
        SelectedAlarm = new ReactivePropertySlim<AlarmItemViewModel?>(null).AddTo(_disposables);
        NextAlarmText = new ReactivePropertySlim<string>("次回アラーム: なし").AddTo(_disposables);

        HasAlarms = Alarms
            .ToReadOnlyReactiveCollection()
            .ObserveProperty(x => x.Count)
            .Select(count => count > 0)
            .ToReadOnlyReactivePropertySlim()
            .AddTo(_disposables);
    }

    private void InitializeCommands()
    {
        AddAlarmCommand = new ReactiveCommand()
            .WithSubscribe(OnAddAlarm)
            .AddTo(_disposables);

        EditAlarmCommand = new ReactiveCommand<AlarmItemViewModel>()
            .WithSubscribe(OnEditAlarm)
            .AddTo(_disposables);

        DeleteAlarmCommand = new ReactiveCommand<AlarmItemViewModel>()
            .WithSubscribe(OnDeleteAlarm)
            .AddTo(_disposables);

        ToggleAlarmCommand = new ReactiveCommand<AlarmItemViewModel>()
            .WithSubscribe(OnToggleAlarm)
            .AddTo(_disposables);

        RefreshCommand = new ReactiveCommand()
            .WithSubscribe(OnRefresh)
            .AddTo(_disposables);
    }

    #endregion

    #region Command Handlers

    private void OnAddAlarm()
    {
        _regionManager.RequestNavigate("MainContentRegion", "AlarmEdit");
    }

    private void OnEditAlarm(AlarmItemViewModel alarmItem)
    {
        var parameters = new NavigationParameters();
        parameters.Add("AlarmId", alarmItem.Id);
        _regionManager.RequestNavigate("MainContentRegion", "AlarmEdit", parameters);
    }

    private async void OnDeleteAlarm(AlarmItemViewModel alarmItem)
    {
        try
        {
            var alarm = await _unitOfWork.Alarms.GetByIdAsync(alarmItem.Id);
            if (alarm != null)
            {
                _unitOfWork.Alarms.Remove(alarm);
                await _unitOfWork.SaveChangesAsync();
                
                Alarms.Remove(alarmItem);
                await UpdateNextAlarmTextAsync();
            }
        }
        catch (Exception ex)
        {
            // TODO: Show error message
            System.Diagnostics.Debug.WriteLine($"Error deleting alarm: {ex.Message}");
        }
    }

    private async void OnToggleAlarm(AlarmItemViewModel alarmItem)
    {
        try
        {
            var isEnabled = !alarmItem.IsEnabled.Value;
            await _unitOfWork.Alarms.ToggleAlarmAsync(alarmItem.Id, isEnabled);
            await _unitOfWork.SaveChangesAsync();
            
            alarmItem.IsEnabled.Value = isEnabled;
            await UpdateNextAlarmTextAsync();
        }
        catch (Exception ex)
        {
            // TODO: Show error message
            System.Diagnostics.Debug.WriteLine($"Error toggling alarm: {ex.Message}");
        }
    }

    private async void OnRefresh()
    {
        await LoadAlarmsAsync();
    }

    #endregion

    #region Data Loading

    /// <summary>
    /// アラーム一覧を読み込み
    /// </summary>
    public async Task LoadAlarmsAsync()
    {
        try
        {
            IsLoading.Value = true;
            System.Diagnostics.Debug.WriteLine("アラーム一覧の読み込み開始");
            
            var alarms = await _unitOfWork.Alarms.GetAllAsync();
            System.Diagnostics.Debug.WriteLine($"データベースから{alarms.Count()}件のアラームを取得");
            
            Alarms.Clear();
            foreach (var alarm in alarms)
            {
                var viewModel = new AlarmItemViewModel(alarm);
                Alarms.Add(viewModel);
                System.Diagnostics.Debug.WriteLine($"アラーム追加: ID={alarm.Id}, Name={alarm.Name}, Time={alarm.Time}");
            }

            System.Diagnostics.Debug.WriteLine($"UI一覧に{Alarms.Count}件のアラームを表示");
            await UpdateNextAlarmTextAsync();
        }
        catch (Exception ex)
        {
            // TODO: Show error message
            System.Diagnostics.Debug.WriteLine($"Error loading alarms: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"スタックトレース: {ex.StackTrace}");
        }
        finally
        {
            IsLoading.Value = false;
        }
    }

    /// <summary>
    /// 次回アラーム情報を更新
    /// </summary>
    private async Task UpdateNextAlarmTextAsync()
    {
        try
        {
            // Get upcoming alarms (placeholder - holidays will be implemented later)
            var upcomingAlarms = await _unitOfWork.Alarms.GetUpcomingAlarmsAsync(1, null);
            var nextAlarm = upcomingAlarms.FirstOrDefault();

            if (nextAlarm.alarm != null && nextAlarm.nextTime.HasValue)
            {
                var nextTime = nextAlarm.nextTime.Value;
                var timeUntil = nextTime - DateTime.Now;
                
                if (timeUntil.TotalDays >= 1)
                {
                    NextAlarmText.Value = $"次回アラーム: {nextTime:M/d HH:mm} ({nextAlarm.alarm.Name})";
                }
                else if (timeUntil.TotalHours >= 1)
                {
                    NextAlarmText.Value = $"次回アラーム: {nextTime:HH:mm} ({nextAlarm.alarm.Name}) - あと{timeUntil.Hours}時間{timeUntil.Minutes}分";
                }
                else
                {
                    NextAlarmText.Value = $"次回アラーム: {nextTime:HH:mm} ({nextAlarm.alarm.Name}) - あと{timeUntil.Minutes}分";
                }
            }
            else
            {
                NextAlarmText.Value = "次回アラーム: なし";
            }
        }
        catch (Exception ex)
        {
            NextAlarmText.Value = "次回アラーム: 取得エラー";
            System.Diagnostics.Debug.WriteLine($"Error updating next alarm text: {ex.Message}");
        }
    }

    /// <summary>
    /// ダミーアラーム作成（テスト用）
    /// </summary>
    private async void CreateDummyAlarm()
    {
        try
        {
            var alarm = new AlarmConfig
            {
                Name = $"テストアラーム {DateTime.Now:HH:mm}",
                Time = TimeSpan.FromHours(DateTime.Now.Hour).Add(TimeSpan.FromMinutes(DateTime.Now.Minute + 1)),
                IsEnabled = true,
                SkipHolidays = true,
                SnoozeMinutes = 5,
                RepeatPattern = new RepeatPattern
                {
                    Type = RepeatType.Once,
                    IntervalDays = 1
                }
            };

            await _unitOfWork.Alarms.AddAsync(alarm);
            await _unitOfWork.SaveChangesAsync();

            var viewModel = new AlarmItemViewModel(alarm);
            Alarms.Add(viewModel);
            await UpdateNextAlarmTextAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error creating dummy alarm: {ex.Message}");
        }
    }

    #endregion

    #region INavigationAware

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        _ = LoadAlarmsAsync();
    }

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    #endregion

    #region IDisposable

    public void Dispose()
    {
        _disposables.Dispose();
    }

    #endregion
}