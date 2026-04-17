using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class AddMemberViewModel : ObservableObject
{
    private readonly MemberService _memberService = new();
    private readonly MembershipService _membershipService = new();
    private readonly QrCodeService _qrService = new();
    private readonly ActivityLogService _logService = new();
    private readonly PaymentService _paymentService = new();

    [ObservableProperty] private string _firstName = string.Empty;
    [ObservableProperty] private string _middleName = string.Empty;
    [ObservableProperty] private string _lastName = string.Empty;
    [ObservableProperty] private string _gender = "Male";
    [ObservableProperty] private DateTimeOffset? _birthDate = new DateTimeOffset(new DateTime(2000, 1, 1));
    [ObservableProperty] private string _contactNumber = string.Empty;
    [ObservableProperty] private string _address = string.Empty;
    [ObservableProperty] private string _emergencyContactName = string.Empty;
    [ObservableProperty] private string _emergencyContactNumber = string.Empty;
    [ObservableProperty] private string _remarks = string.Empty;
    [ObservableProperty] private MembershipPlan? _selectedPlan;
    [ObservableProperty] private DateTimeOffset? _startDate = DateTimeOffset.Now;
    [ObservableProperty] private ObservableCollection<MembershipPlan> _plans = new();
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _isEditMode;
    [ObservableProperty] private int _editMemberId;

    public event Action<Member>? MemberSaved;

    [RelayCommand]
    public void LoadPlans()
    {
        var list = _membershipService.GetActivePlans();
        Plans = new ObservableCollection<MembershipPlan>(list);
    }

    public void LoadMemberForEdit(Member member)
    {
        IsEditMode = true;
        EditMemberId = member.MemberId;
        FirstName = member.FirstName;
        MiddleName = member.MiddleName ?? string.Empty;
        LastName = member.LastName;
        Gender = member.Gender ?? "Male";
        BirthDate = member.BirthDate.HasValue
            ? new DateTimeOffset(member.BirthDate.Value)
            : new DateTimeOffset(new DateTime(2000, 1, 1));
        ContactNumber = member.ContactNumber ?? string.Empty;
        Address = member.Address ?? string.Empty;
        EmergencyContactName = member.EmergencyContactName ?? string.Empty;
        EmergencyContactNumber = member.EmergencyContactNumber ?? string.Empty;
        Remarks = member.Remarks ?? string.Empty;
    }

    [RelayCommand]
    private void Save()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
        {
            ErrorMessage = "First name and last name are required.";
            return;
        }

        if (IsEditMode)
        {
            var member = new Member
            {
                MemberId = EditMemberId,
                FirstName = FirstName.Trim(),
                MiddleName = string.IsNullOrWhiteSpace(MiddleName) ? null : MiddleName.Trim(),
                LastName = LastName.Trim(),
                Gender = Gender,
                BirthDate = (BirthDate ?? DateTimeOffset.Now).DateTime,
                ContactNumber = string.IsNullOrWhiteSpace(ContactNumber) ? null : ContactNumber.Trim(),
                Address = string.IsNullOrWhiteSpace(Address) ? null : Address.Trim(),
                EmergencyContactName = string.IsNullOrWhiteSpace(EmergencyContactName) ? null : EmergencyContactName.Trim(),
                EmergencyContactNumber = string.IsNullOrWhiteSpace(EmergencyContactNumber) ? null : EmergencyContactNumber.Trim(),
                Remarks = string.IsNullOrWhiteSpace(Remarks) ? null : Remarks.Trim()
            };
            _memberService.UpdateMember(member);

            if (AuthService.CurrentUser != null)
                _logService.Log(AuthService.CurrentUser.UserId, "MemberUpdate", $"Updated member: {member.FullName}");

            MemberSaved?.Invoke(member);
        }
        else
        {
            if (SelectedPlan == null)
            {
                ErrorMessage = "Please select a membership plan.";
                return;
            }

            var member = new Member
            {
                FirstName = FirstName.Trim(),
                MiddleName = string.IsNullOrWhiteSpace(MiddleName) ? null : MiddleName.Trim(),
                LastName = LastName.Trim(),
                Gender = Gender,
                BirthDate = (BirthDate ?? DateTimeOffset.Now).DateTime,
                ContactNumber = string.IsNullOrWhiteSpace(ContactNumber) ? null : ContactNumber.Trim(),
                Address = string.IsNullOrWhiteSpace(Address) ? null : Address.Trim(),
                EmergencyContactName = string.IsNullOrWhiteSpace(EmergencyContactName) ? null : EmergencyContactName.Trim(),
                EmergencyContactNumber = string.IsNullOrWhiteSpace(EmergencyContactNumber) ? null : EmergencyContactNumber.Trim(),
                Remarks = string.IsNullOrWhiteSpace(Remarks) ? null : Remarks.Trim()
            };

            var saved = _memberService.RegisterMember(member);

            // Generate QR code
            _qrService.SaveQrCodeImage(saved.MemberCode);

            // Assign membership
            var membership = _membershipService.AssignMembership(
                saved.MemberId,
                SelectedPlan.PlanId,
                (StartDate ?? DateTimeOffset.Now).DateTime,
                AuthService.CurrentUser?.UserId);

            // Auto-record full payment
            _paymentService.RecordAutoPayment(
                membership.MembershipId, saved.MemberId,
                SelectedPlan.Price, AuthService.CurrentUser?.UserId);

            if (AuthService.CurrentUser != null)
                _logService.Log(AuthService.CurrentUser.UserId, "MemberRegistration",
                    $"Registered member: {saved.FullName} ({saved.MemberCode})");

            MemberSaved?.Invoke(saved);
        }
    }
}
