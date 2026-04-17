using GymMembership.Models;
using GymMembership.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;

namespace GymMembership.Views;

public sealed partial class WalkInPage : Page
{
    public WalkInViewModel ViewModel { get; } = new();

    public WalkInPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.LoadCommand.Execute(null);
    }

    private void NameSearchBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
            ViewModel.SearchByNameCommand.Execute(null);
    }

    private void VisitorNameBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
            ViewModel.RecordVisitorCommand.Execute(null);
    }

    private void MemberResult_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is Member member)
            ViewModel.RecordMemberWalkInCommand.Execute(member);
    }

    private void ForceTimeOut_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.DataContext is Attendance attendance)
            ViewModel.ForceTimeOutCommand.Execute(attendance.AttendanceId);
    }

    private void ForceVisitorTimeOut_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.DataContext is WalkInVisitor visitor)
            ViewModel.ForceVisitorTimeOutCommand.Execute(visitor.WalkInVisitorId);
    }
}
