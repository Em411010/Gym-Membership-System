using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class WalkInViewModel : ObservableObject
{
    private readonly AttendanceService _attendanceService = new();
    private readonly MemberService _memberService = new();
    private readonly PaymentService _paymentService = new();
    private readonly SettingsService _settingsService = new();

    // Member walk-in search
    [ObservableProperty] private string _nameSearch = string.Empty;
    [ObservableProperty] private ObservableCollection<Member> _nameSearchResults = new();
    [ObservableProperty] private string _memberResult = string.Empty;

    // Non-member visitor form
    [ObservableProperty] private string _visitorName = string.Empty;
    [ObservableProperty] private string _visitorPhone = string.Empty;
    [ObservableProperty] private decimal _visitorFee;
    [ObservableProperty] private string _visitorResult = string.Empty;

    // Live lists
    [ObservableProperty] private ObservableCollection<Attendance> _membersCurrentlyInside = new();
    [ObservableProperty] private ObservableCollection<WalkInVisitor> _visitorsCurrentlyInside = new();
    [ObservableProperty] private ObservableCollection<Attendance> _todayMemberAttendance = new();
    [ObservableProperty] private ObservableCollection<WalkInVisitor> _todayVisitors = new();

    [RelayCommand]
    public void Load()
    {
        VisitorFee = _settingsService.GetSettings().WalkInFee;
        Refresh();
    }

    [RelayCommand]
    private void Refresh()
    {
        MembersCurrentlyInside = new ObservableCollection<Attendance>(_attendanceService.GetCurrentlyInGym());
        VisitorsCurrentlyInside = new ObservableCollection<WalkInVisitor>(_attendanceService.GetCurrentWalkInVisitors());
        TodayMemberAttendance = new ObservableCollection<Attendance>(_attendanceService.GetTodayAttendance());
        TodayVisitors = new ObservableCollection<WalkInVisitor>(_attendanceService.GetTodayWalkInVisitors());
    }

    [RelayCommand]
    private void SearchByName()
    {
        if (string.IsNullOrWhiteSpace(NameSearch)) return;
        var results = _memberService.SearchMembers(NameSearch.Trim());
        NameSearchResults = new ObservableCollection<Member>(results);
    }

    [RelayCommand]
    private void RecordMemberWalkIn(Member member)
    {
        var (message, _, isTimeIn) = _attendanceService.ProcessManualAttendance(
            member.MemberId, AuthService.CurrentUser?.UserId);
        MemberResult = message;

        if (isTimeIn)
        {
            var fee = _settingsService.GetSettings().WalkInFee;
            _paymentService.RecordWalkInPayment(member.MemberId, fee, AuthService.CurrentUser?.UserId);
        }

        Refresh();
    }

    [RelayCommand]
    private void ForceTimeOut(int attendanceId)
    {
        var message = _attendanceService.ForceTimeOut(attendanceId, AuthService.CurrentUser?.UserId);
        MemberResult = message;
        Refresh();
    }

    [RelayCommand]
    private void RecordVisitor()
    {
        if (string.IsNullOrWhiteSpace(VisitorName))
        {
            VisitorResult = "Please enter a visitor name.";
            return;
        }

        var name = VisitorName.Trim();
        var phone = string.IsNullOrWhiteSpace(VisitorPhone) ? null : VisitorPhone.Trim();
        _attendanceService.RecordWalkInVisitor(name, phone, VisitorFee, AuthService.CurrentUser?.UserId);

        VisitorResult = $"Visit recorded for {name}.";
        VisitorName = string.Empty;
        VisitorPhone = string.Empty;
        Refresh();
    }

    [RelayCommand]
    private void ForceVisitorTimeOut(int visitorId)
    {
        var message = _attendanceService.TimeOutWalkInVisitor(visitorId, AuthService.CurrentUser?.UserId);
        VisitorResult = message;
        Refresh();
    }
}
