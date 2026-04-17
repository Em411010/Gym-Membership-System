using GymMembership.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace GymMembership.Views;

public sealed partial class SettingsPage : Page
{
    public SettingsViewModel ViewModel { get; } = new();

    public SettingsPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.LoadCommand.Execute(null);
    }

    private void CurrentPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        => ViewModel.CurrentPassword = CurrentPasswordBox.Password;

    private void NewPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        => ViewModel.NewPassword = NewPasswordBox.Password;

    private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        => ViewModel.ConfirmPassword = ConfirmPasswordBox.Password;
}
