using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;

namespace GymMembership.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly SettingsService _settingsService = new();
    private readonly AuthService _authService = new();
    private readonly ActivityLogService _logService = new();

    [ObservableProperty] private string _gymName = string.Empty;
    [ObservableProperty] private string _gymAddress = string.Empty;
    [ObservableProperty] private string _contactNumber = string.Empty;
    [ObservableProperty] private string _logoPath = string.Empty;
    [ObservableProperty] private string _walkInFeeText = string.Empty;
    [ObservableProperty] private string _message = string.Empty;

    // Change password
    [ObservableProperty] private string _currentPassword = string.Empty;
    [ObservableProperty] private string _newPassword = string.Empty;
    [ObservableProperty] private string _confirmPassword = string.Empty;
    [ObservableProperty] private string _passwordMessage = string.Empty;

    [RelayCommand]
    public void Load()
    {
        var settings = _settingsService.GetSettings();
        GymName = settings.GymName;
        GymAddress = settings.GymAddress ?? string.Empty;
        ContactNumber = settings.ContactNumber ?? string.Empty;
        LogoPath = settings.LogoPath ?? string.Empty;
        WalkInFeeText = settings.WalkInFee.ToString("F2");
    }

    [RelayCommand]
    private void SaveSettings()
    {
        Message = string.Empty;
        var settings = new Setting
        {
            GymName = GymName.Trim(),
            GymAddress = string.IsNullOrWhiteSpace(GymAddress) ? null : GymAddress.Trim(),
            ContactNumber = string.IsNullOrWhiteSpace(ContactNumber) ? null : ContactNumber.Trim(),
            LogoPath = string.IsNullOrWhiteSpace(LogoPath) ? null : LogoPath.Trim(),
            WalkInFee = decimal.TryParse(WalkInFeeText, out var fee) ? fee : 0
        };
        _settingsService.SaveSettings(settings);

        if (AuthService.CurrentUser != null)
            _logService.Log(AuthService.CurrentUser.UserId, "SettingsUpdate", "Updated gym settings");

        Message = "Settings saved successfully.";
    }

    [RelayCommand]
    private void ChangePassword()
    {
        PasswordMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(CurrentPassword) || string.IsNullOrWhiteSpace(NewPassword))
        { PasswordMessage = "Please fill in all password fields."; return; }

        if (NewPassword != ConfirmPassword)
        { PasswordMessage = "New passwords do not match."; return; }

        if (NewPassword.Length < 6)
        { PasswordMessage = "Password must be at least 6 characters."; return; }

        if (AuthService.CurrentUser == null)
        { PasswordMessage = "No user logged in."; return; }

        var success = _authService.ChangePassword(AuthService.CurrentUser.UserId, CurrentPassword, NewPassword);
        if (success)
        {
            _logService.Log(AuthService.CurrentUser.UserId, "PasswordChange", "Changed own password");
            PasswordMessage = "Password changed successfully.";
            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
        }
        else
        {
            PasswordMessage = "Current password is incorrect.";
        }
    }

    [RelayCommand]
    private void Backup()
    {
        try
        {
            var path = _settingsService.BackupDatabase();
            if (AuthService.CurrentUser != null)
                _logService.Log(AuthService.CurrentUser.UserId, "Backup", $"Database backed up to: {path}");
            Message = $"Backup saved to: {path}";
        }
        catch (Exception ex)
        {
            Message = $"Backup failed: {ex.Message}";
        }
    }
}
