using GymMembership.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace GymMembership.Views;

public sealed partial class LoginPage : UserControl
{
    public LoginViewModel ViewModel { get; } = new();

    public event EventHandler? LoginSucceeded;

    public LoginPage()
    {
        this.InitializeComponent();
        ViewModel.LoginSucceeded += () => LoginSucceeded?.Invoke(this, EventArgs.Empty);
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        ViewModel.Password = PasswordBox.Password;
    }

    private void PasswordBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
        {
            ViewModel.LoginCommand.Execute(null);
        }
    }

    public void Reset()
    {
        ViewModel.Username = string.Empty;
        ViewModel.Password = string.Empty;
        PasswordBox.Password = string.Empty;
        ViewModel.ErrorMessage = string.Empty;
        UsernameBox.Focus(FocusState.Programmatic);
    }
}
