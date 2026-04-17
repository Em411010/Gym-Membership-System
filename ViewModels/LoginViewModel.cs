using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Services;

namespace GymMembership.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly AuthService _authService = new();
    private readonly ActivityLogService _logService = new();

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    public event Action? LoginSucceeded;

    [RelayCommand]
    private void Login()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Please enter username and password.";
            return;
        }

        IsLoading = true;
        var user = _authService.Login(Username, Password);
        IsLoading = false;

        if (user != null)
        {
            _logService.Log(user.UserId, "Login", $"{user.FullName} logged in");
            LoginSucceeded?.Invoke();
        }
        else
        {
            ErrorMessage = "Invalid username or password.";
        }
    }
}
