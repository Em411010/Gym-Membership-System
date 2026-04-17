using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class MembershipAssignmentViewModel : ObservableObject
{
    private readonly MemberService _memberService = new();
    private readonly MembershipService _membershipService = new();
    private readonly ActivityLogService _logService = new();
    private readonly PaymentService _paymentService = new();

    [ObservableProperty] private ObservableCollection<Member> _members = new();
    [ObservableProperty] private ObservableCollection<MembershipPlan> _plans = new();
    [ObservableProperty] private ObservableCollection<Membership> _memberships = new();
    [ObservableProperty] private Member? _selectedMember;
    [ObservableProperty] private MembershipPlan? _selectedPlan;
    [ObservableProperty] private Membership? _activeMembership;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private string _successMessage = string.Empty;
    [ObservableProperty] private string _searchText = string.Empty;

    [RelayCommand]
    public void Load()
    {
        Members = new ObservableCollection<Member>(_memberService.GetAllActiveMembers());
        Plans = new ObservableCollection<MembershipPlan>(_membershipService.GetActivePlans());
        Memberships = new ObservableCollection<Membership>(_membershipService.GetAllMembershipsWithDetails());
    }

    [RelayCommand]
    private void SearchMembers()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
            Members = new ObservableCollection<Member>(_memberService.GetAllActiveMembers());
        else
            Members = new ObservableCollection<Member>(_memberService.SearchMembers(SearchText));
    }

    partial void OnSelectedMemberChanged(Member? value)
    {
        if (value != null)
            ActiveMembership = _membershipService.GetActiveMembership(value.MemberId);
        else
            ActiveMembership = null;
    }

    [RelayCommand]
    private void Renew()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;

        if (SelectedMember == null)
        { ErrorMessage = "Please select a member."; return; }
        if (SelectedPlan == null)
        { ErrorMessage = "Please select a plan."; return; }

        var membership = _membershipService.RenewMembership(
            SelectedMember.MemberId,
            SelectedPlan.PlanId,
            AuthService.CurrentUser?.UserId);

        // Auto-record full payment
        if (membership != null)
            _paymentService.RecordAutoPayment(
                membership.MembershipId, SelectedMember.MemberId,
                SelectedPlan.Price, AuthService.CurrentUser?.UserId);

        if (AuthService.CurrentUser != null)
            _logService.Log(AuthService.CurrentUser.UserId, "MembershipRenewal",
                $"Renewed membership for {SelectedMember.FullName} with {SelectedPlan.PlanName}");

        SuccessMessage = $"Membership renewed for {SelectedMember.FullName} until {membership?.EndDate:MMM dd, yyyy}";
        ActiveMembership = _membershipService.GetActiveMembership(SelectedMember.MemberId);
        Memberships = new ObservableCollection<Membership>(_membershipService.GetAllMembershipsWithDetails());
    }

    [RelayCommand]
    private void Suspend(Membership membership)
    {
        _membershipService.SuspendMembership(membership.MembershipId);
        if (AuthService.CurrentUser != null)
            _logService.Log(AuthService.CurrentUser.UserId, "MembershipSuspend",
                $"Suspended membership #{membership.MembershipId}");
        Load();
    }

    [RelayCommand]
    private void Activate(Membership membership)
    {
        _membershipService.ActivateMembership(membership.MembershipId);
        if (AuthService.CurrentUser != null)
            _logService.Log(AuthService.CurrentUser.UserId, "MembershipActivate",
                $"Activated membership #{membership.MembershipId}");
        Load();
    }
}
