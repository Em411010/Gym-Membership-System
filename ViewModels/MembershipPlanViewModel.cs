using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class MembershipPlanViewModel : ObservableObject
{
    private readonly MembershipService _membershipService = new();
    private readonly ActivityLogService _logService = new();

    [ObservableProperty] private ObservableCollection<MembershipPlan> _plans = new();
    [ObservableProperty] private MembershipPlan? _selectedPlan;

    // Form fields
    [ObservableProperty] private string _planName = string.Empty;
    [ObservableProperty] private string _durationDays = string.Empty;
    [ObservableProperty] private string _price = string.Empty;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private bool _isActive = true;
    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private string _errorMessage = string.Empty;

    [RelayCommand]
    public void LoadPlans()
    {
        var list = _membershipService.GetAllPlans();
        Plans = new ObservableCollection<MembershipPlan>(list);
    }

    [RelayCommand]
    private void SelectPlan(MembershipPlan plan)
    {
        SelectedPlan = plan;
        PlanName = plan.PlanName;
        DurationDays = plan.DurationDays.ToString();
        Price = plan.Price.ToString("N2");
        Description = plan.Description ?? string.Empty;
        IsActive = plan.IsActive;
        IsEditing = true;
    }

    [RelayCommand]
    private void NewPlan()
    {
        SelectedPlan = null;
        PlanName = string.Empty;
        DurationDays = string.Empty;
        Price = string.Empty;
        Description = string.Empty;
        IsActive = true;
        IsEditing = false;
        ErrorMessage = string.Empty;
    }

    [RelayCommand]
    private void Save()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(PlanName))
        { ErrorMessage = "Plan name is required."; return; }

        if (!int.TryParse(DurationDays, out int days) || days <= 0)
        { ErrorMessage = "Duration must be a positive number of days."; return; }

        if (!decimal.TryParse(Price, out decimal price) || price < 0)
        { ErrorMessage = "Price must be a valid non-negative number."; return; }

        if (IsEditing && SelectedPlan != null)
        {
            SelectedPlan.PlanName = PlanName.Trim();
            SelectedPlan.DurationDays = days;
            SelectedPlan.Price = price;
            SelectedPlan.Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();
            SelectedPlan.IsActive = IsActive;
            _membershipService.UpdatePlan(SelectedPlan);

            if (AuthService.CurrentUser != null)
                _logService.Log(AuthService.CurrentUser.UserId, "PlanUpdate", $"Updated plan: {PlanName}");
        }
        else
        {
            var plan = new MembershipPlan
            {
                PlanName = PlanName.Trim(),
                DurationDays = days,
                Price = price,
                Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
                IsActive = IsActive
            };
            _membershipService.AddPlan(plan);

            if (AuthService.CurrentUser != null)
                _logService.Log(AuthService.CurrentUser.UserId, "PlanCreate", $"Created plan: {PlanName}");
        }

        LoadPlans();
        NewPlan();
    }

    [RelayCommand]
    private void ArchivePlan(MembershipPlan plan)
    {
        _membershipService.ArchivePlan(plan.PlanId);
        LoadPlans();
    }
}
