using GymMembership.ViewModels;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace GymMembership.Views;

public sealed partial class AttendanceLogsPage : Page
{
    public AttendanceLogsViewModel ViewModel { get; } = new();

    public AttendanceLogsPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.ShowTodayCommand.Execute(null);
    }
}
