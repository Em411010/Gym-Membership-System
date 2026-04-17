using GymMembership.Models;
using GymMembership.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace GymMembership.Views;

public sealed partial class StaffManagementPage : Page
{
    public StaffManagementViewModel ViewModel { get; } = new();

    public StaffManagementPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.LoadCommand.Execute(null);
    }

    private void EditStaff_Click(object sender, RoutedEventArgs e)
    {
        if (sender is HyperlinkButton btn && btn.Tag is User user)
            ViewModel.SelectStaffCommand.Execute(user);
    }

    private void ResetPwd_Click(object sender, RoutedEventArgs e)
    {
        if (sender is HyperlinkButton btn && btn.Tag is User user)
            ViewModel.ResetPasswordCommand.Execute(user);
    }

    private void ToggleActive_Click(object sender, RoutedEventArgs e)
    {
        if (sender is HyperlinkButton btn && btn.Tag is User user)
            ViewModel.ToggleActiveCommand.Execute(user);
    }

    private void StaffPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        => ViewModel.Password = StaffPasswordBox.Password;
}
