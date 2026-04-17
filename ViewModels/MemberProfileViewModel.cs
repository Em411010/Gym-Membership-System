using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class MemberProfileViewModel : ObservableObject
{
    private readonly MemberService _memberService = new();
    private readonly MembershipService _membershipService = new();
    private readonly PaymentService _paymentService = new();
    private readonly AttendanceService _attendanceService = new();
    private readonly QrCodeService _qrService = new();
    private readonly PdfExportService _pdfService = new();

    [ObservableProperty] private Member? _member;
    [ObservableProperty] private Membership? _activeMembership;
    [ObservableProperty] private ObservableCollection<Membership> _memberships = new();
    [ObservableProperty] private ObservableCollection<Payment> _payments = new();
    [ObservableProperty] private ObservableCollection<Attendance> _attendances = new();
    [ObservableProperty] private byte[]? _qrCodeImage;

    public event Action<Member>? EditRequested;

    [RelayCommand]
    public void Load(int memberId)
    {
        Member = _memberService.GetMemberById(memberId);
        if (Member == null) return;

        ActiveMembership = _membershipService.GetActiveMembership(memberId);
        Memberships = new ObservableCollection<Membership>(_membershipService.GetMemberMemberships(memberId));
        Payments = new ObservableCollection<Payment>(_paymentService.GetPaymentsByMember(memberId));
        Attendances = new ObservableCollection<Attendance>(_attendanceService.GetAttendanceByMember(memberId));
        QrCodeImage = _qrService.GenerateQrCodeBytes(Member.QrCodeValue);
    }

    [RelayCommand]
    private void Edit()
    {
        if (Member != null)
            EditRequested?.Invoke(Member);
    }

    [RelayCommand]
    private void RevokeMembership()
    {
        if (ActiveMembership == null || Member == null) return;
        _membershipService.RevokeMembership(ActiveMembership.MembershipId, AuthService.CurrentUser?.UserId);
        Load(Member.MemberId);
    }

    [RelayCommand]
    private void PrintQrCode()
    {
        if (Member == null) return;
        var path = _pdfService.ExportMemberQrCard(Member, ActiveMembership);
        PdfExportService.OpenPdf(path);
    }

    [ObservableProperty] private string _exportStatus = string.Empty;
}
