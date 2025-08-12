using Prism.Mvvm;
using Prism.Regions;

namespace WindowsAlarmApp.ViewModels;

public class MainViewModel : BindableBase, INavigationAware
{
    private readonly IRegionManager _regionManager;

    public MainViewModel(IRegionManager regionManager)
    {
        _regionManager = regionManager ?? throw new ArgumentNullException(nameof(regionManager));
    }

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        // メインページが表示されたらアラーム一覧を表示
        _regionManager.RequestNavigate("MainContentRegion", "AlarmList");
    }

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }
}
