using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class QrAttendanceViewModel : ObservableObject
{
    private readonly AttendanceService _attendanceService = new();
    private readonly MemberService _memberService = new();
    private readonly MembershipService _membershipService = new();
    private readonly QrCodeService _qrService = new();

    [ObservableProperty] private string _scanInput = string.Empty;
    [ObservableProperty] private string _resultMessage = string.Empty;
    [ObservableProperty] private string _resultType = string.Empty;
    [ObservableProperty] private Member? _scannedMember;
    [ObservableProperty] private Membership? _scannedMembership;
    [ObservableProperty] private byte[]? _memberQrImage;
    [ObservableProperty] private ObservableCollection<Attendance> _recentScans = new();
    [ObservableProperty] private ObservableCollection<Attendance> _currentlyInGym = new();

    [RelayCommand]
    public void LoadRecentScans()
    {
        RecentScans = new ObservableCollection<Attendance>(_attendanceService.GetTodayAttendance());
        CurrentlyInGym = new ObservableCollection<Attendance>(_attendanceService.GetCurrentlyInGym());
    }

    [RelayCommand]
    private void ProcessScan()
    {
        if (string.IsNullOrWhiteSpace(ScanInput))
            return;

        var qrValue = ScanInput.Trim();
        ScanInput = string.Empty;

        var (attendance, message) = _attendanceService.ProcessScan(qrValue, AuthService.CurrentUser?.UserId);

        ResultMessage = message;

        if (attendance != null && (attendance.Status == "TimedIn" || attendance.Status == "Completed"))
        {
            ResultType = "success";
            ScannedMember = _memberService.GetMemberByQrCode(qrValue);
            if (ScannedMember != null)
            {
                ScannedMembership = _membershipService.GetActiveMembership(ScannedMember.MemberId);
                MemberQrImage = _qrService.GenerateQrCodeBytes(ScannedMember.QrCodeValue);
            }
        }
        else
        {
            ResultType = "error";
            ScannedMember = _memberService.GetMemberByQrCode(qrValue);
            if (ScannedMember != null)
            {
                // Show the most recent membership (expired/suspended) so staff can see its status
                ScannedMembership = _membershipService.GetLatestMembership(ScannedMember.MemberId);
                MemberQrImage = _qrService.GenerateQrCodeBytes(ScannedMember.QrCodeValue);
            }
            else
            {
                ScannedMembership = null;
                MemberQrImage = null;
            }
        }

        LoadRecentScans();
    }

    [RelayCommand]
    private void ClearResult()
    {
        ResultMessage = string.Empty;
        ResultType = string.Empty;
        ScannedMember = null;
        ScannedMembership = null;
        MemberQrImage = null;
    }

    [RelayCommand]
    private void ForceTimeOut(int attendanceId)
    {
        _attendanceService.ForceTimeOut(attendanceId, AuthService.CurrentUser?.UserId);
        LoadRecentScans();
    }
}
