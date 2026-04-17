using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;

namespace GymMembership.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly MemberService _memberService = new();
    private readonly MembershipService _membershipService = new();
    private readonly AttendanceService _attendanceService = new();
    private readonly PaymentService _paymentService = new();

    [ObservableProperty] private int _totalMembers;
    [ObservableProperty] private int _activeMembers;
    [ObservableProperty] private int _expiredMembers;
    [ObservableProperty] private int _suspendedMembers;
    [ObservableProperty] private int _todayTimeIns;
    [ObservableProperty] private int _todayTimeOuts;
    [ObservableProperty] private int _currentlyInside;
    [ObservableProperty] private decimal _monthlyIncome;
    [ObservableProperty] private decimal _todayIncome;
    [ObservableProperty] private decimal _pendingBalances;
    [ObservableProperty] private List<Membership> _expiringMemberships = new();
    [ObservableProperty] private List<Attendance> _recentAttendance = new();

    [RelayCommand]
    public void LoadData()
    {
        _membershipService.AutoExpireMemberships();

        TotalMembers = _memberService.GetTotalMembersCount();
        ActiveMembers = _membershipService.GetActiveMembersCount();
        ExpiredMembers = _membershipService.GetExpiredMembersCount();
        SuspendedMembers = _membershipService.GetSuspendedMembersCount();
        TodayTimeIns = _attendanceService.GetTodayTimeInCount();
        TodayTimeOuts = _attendanceService.GetTodayTimeOutCount();
        CurrentlyInside = _attendanceService.GetCurrentlyInsideCount();
        MonthlyIncome = _paymentService.GetTotalIncomeForMonth(DateTime.Now);
        TodayIncome = _paymentService.GetTotalIncomeForToday();
        PendingBalances = _paymentService.GetTotalPendingBalances();
        ExpiringMemberships = _membershipService.GetExpiringMemberships(7);
        RecentAttendance = _attendanceService.GetTodayAttendance().Take(10).ToList();
    }
}
