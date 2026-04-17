using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class PaymentViewModel : ObservableObject
{
    private readonly MemberService _memberService = new();
    private readonly MembershipService _membershipService = new();
    private readonly PaymentService _paymentService = new();
    private readonly ActivityLogService _logService = new();

    [ObservableProperty] private ObservableCollection<Member> _members = new();
    [ObservableProperty] private Member? _selectedMember;
    [ObservableProperty] private Membership? _activeMembership;
    [ObservableProperty] private string _amountPaid = string.Empty;
    [ObservableProperty] private string _paymentMethod = "Cash";
    [ObservableProperty] private string _referenceNumber = string.Empty;
    [ObservableProperty] private string _remarks = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private string _successMessage = string.Empty;
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private ObservableCollection<Payment> _recentPayments = new();

    public List<string> PaymentMethods { get; } = new() { "Cash", "GCash", "Bank Transfer", "Other" };

    [RelayCommand]
    public void Load()
    {
        Members = new ObservableCollection<Member>(_memberService.GetAllActiveMembers());
        RecentPayments = new ObservableCollection<Payment>(_paymentService.GetAllPayments().Take(20).ToList());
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
    private void RecordPayment()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;

        if (SelectedMember == null)
        { ErrorMessage = "Please select a member."; return; }
        if (ActiveMembership == null)
        { ErrorMessage = "No active membership found for this member."; return; }
        if (!decimal.TryParse(AmountPaid, out decimal amount) || amount <= 0)
        { ErrorMessage = "Please enter a valid amount."; return; }
        if (amount > ActiveMembership.RemainingBalance)
        { ErrorMessage = $"Amount exceeds remaining balance of {ActiveMembership.RemainingBalance:N2}."; return; }

        try
        {
            _paymentService.RecordPayment(
                ActiveMembership.MembershipId,
                SelectedMember.MemberId,
                amount,
                PaymentMethod,
                string.IsNullOrWhiteSpace(ReferenceNumber) ? null : ReferenceNumber.Trim(),
                AuthService.CurrentUser?.UserId,
                string.IsNullOrWhiteSpace(Remarks) ? null : Remarks.Trim());

            if (AuthService.CurrentUser != null)
                _logService.Log(AuthService.CurrentUser.UserId, "PaymentRecord",
                    $"Recorded payment of {amount:N2} for {SelectedMember.FullName}");

            SuccessMessage = $"Payment of {amount:N2} recorded for {SelectedMember.FullName}.";
            AmountPaid = string.Empty;
            ReferenceNumber = string.Empty;
            Remarks = string.Empty;

            // Refresh
            ActiveMembership = _membershipService.GetActiveMembership(SelectedMember.MemberId);
            RecentPayments = new ObservableCollection<Payment>(_paymentService.GetAllPayments().Take(20).ToList());
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }
}
