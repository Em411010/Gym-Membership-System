using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class AttendanceLogsViewModel : ObservableObject
{
    private readonly AttendanceService _attendanceService = new();

    [ObservableProperty] private ObservableCollection<Attendance> _attendances = new();
    [ObservableProperty] private ObservableCollection<WalkInVisitor> _walkInVisitors = new();
    [ObservableProperty] private DateTimeOffset? _startDate = DateTimeOffset.Now;
    [ObservableProperty] private DateTimeOffset? _endDate = DateTimeOffset.Now;
    [ObservableProperty] private string _filterStatus = "All";
    [ObservableProperty] private int _totalRecords;
    [ObservableProperty] private int _totalVisitors;
    [ObservableProperty] private int _currentlyInside;

    public List<string> StatusFilters { get; } = new()
    {
        "All", "TimedIn", "Completed", "RejectedExpired", "RejectedSuspended", "RejectedDuplicate"
    };

    [RelayCommand]
    public void Load()
    {
        var start = (StartDate ?? DateTimeOffset.Now).DateTime;
        var end = (EndDate ?? DateTimeOffset.Now).DateTime;

        var list = _attendanceService.GetAttendanceByDateRange(start, end);
        if (FilterStatus != "All")
            list = list.Where(a => a.Status == FilterStatus).ToList();
        Attendances = new ObservableCollection<Attendance>(list);
        TotalRecords = list.Count;

        var visitors = _attendanceService.GetWalkInVisitorsByDateRange(start, end);
        WalkInVisitors = new ObservableCollection<WalkInVisitor>(visitors);
        TotalVisitors = visitors.Count;

        CurrentlyInside = _attendanceService.GetCurrentlyInsideCount();
    }

    [RelayCommand]
    private void ShowToday()
    {
        StartDate = DateTimeOffset.Now.Date;
        EndDate = DateTimeOffset.Now.Date;
        Load();
    }

    [RelayCommand]
    private void ShowThisWeek()
    {
        var today = DateTime.Now;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        StartDate = startOfWeek;
        EndDate = DateTimeOffset.Now.Date;
        Load();
    }

    [RelayCommand]
    private void ShowThisMonth()
    {
        StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        EndDate = DateTimeOffset.Now.Date;
        Load();
    }
}
