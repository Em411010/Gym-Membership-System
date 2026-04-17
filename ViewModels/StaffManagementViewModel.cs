using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class StaffManagementViewModel : ObservableObject
{
    private readonly StaffService _staffService = new();
    private readonly ActivityLogService _logService = new();

    [ObservableProperty] private ObservableCollection<User> _staff = new();
    [ObservableProperty] private User? _selectedStaff;

    // Form
    [ObservableProperty] private string _fullName = string.Empty;
    [ObservableProperty] private string _username = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _role = "Staff";
    [ObservableProperty] private string _contactNumber = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotEditing))]
    private bool _isEditing;

    public bool IsNotEditing => !IsEditing;

    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private string _successMessage = string.Empty;

    public List<string> Roles { get; } = new() { "Admin", "Staff" };

    [RelayCommand]
    public void Load()
    {
        Staff = new ObservableCollection<User>(_staffService.GetAllStaff());
    }

    [RelayCommand]
    private void SelectStaff(User user)
    {
        SelectedStaff = user;
        FullName = user.FullName;
        Username = user.Username;
        Role = user.Role;
        ContactNumber = user.ContactNumber ?? string.Empty;
        Password = string.Empty;
        IsEditing = true;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
    }

    [RelayCommand]
    private void NewStaff()
    {
        SelectedStaff = null;
        FullName = string.Empty;
        Username = string.Empty;
        Password = string.Empty;
        Role = "Staff";
        ContactNumber = string.Empty;
        IsEditing = false;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
    }

    [RelayCommand]
    private void Save()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(FullName))
        { ErrorMessage = "Full name is required."; return; }
        if (string.IsNullOrWhiteSpace(Username))
        { ErrorMessage = "Username is required."; return; }

        if (IsEditing && SelectedStaff != null)
        {
            SelectedStaff.FullName = FullName.Trim();
            SelectedStaff.Role = Role;
            SelectedStaff.ContactNumber = string.IsNullOrWhiteSpace(ContactNumber) ? null : ContactNumber.Trim();
            _staffService.UpdateStaff(SelectedStaff);

            if (AuthService.CurrentUser != null)
                _logService.Log(AuthService.CurrentUser.UserId, "StaffUpdate", $"Updated staff: {FullName}");

            SuccessMessage = "Staff updated successfully.";
        }
        else
        {
            if (string.IsNullOrWhiteSpace(Password))
            { ErrorMessage = "Password is required for new staff."; return; }

            try
            {
                _staffService.AddStaff(FullName.Trim(), Username.Trim(), Password,
                    Role, string.IsNullOrWhiteSpace(ContactNumber) ? null : ContactNumber.Trim());

                if (AuthService.CurrentUser != null)
                    _logService.Log(AuthService.CurrentUser.UserId, "StaffCreate", $"Created staff: {FullName}");

                SuccessMessage = "Staff added successfully.";
            }
            catch (InvalidOperationException ex)
            {
                ErrorMessage = ex.Message;
                return;
            }
        }

        Load();
        NewStaff();
    }

    [RelayCommand]
    private void ResetPassword(User user)
    {
        _staffService.ResetPassword(user.UserId, "password123");
        SuccessMessage = $"Password reset to 'password123' for {user.FullName}.";
    }

    [RelayCommand]
    private void ToggleActive(User user)
    {
        _staffService.SetActiveStatus(user.UserId, !user.IsActive);
        Load();
    }
}
