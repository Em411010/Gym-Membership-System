using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class AuditLogViewModel : ObservableObject
{
    private readonly ActivityLogService _logService = new();

    [ObservableProperty] private ObservableCollection<ActivityLog> _logs = new();
    [ObservableProperty] private DateTimeOffset? _startDate = DateTimeOffset.Now.AddDays(-7);
    [ObservableProperty] private DateTimeOffset? _endDate = DateTimeOffset.Now;

    [RelayCommand]
    public void Load()
    {
        var list = _logService.GetLogsByDateRange((StartDate ?? DateTimeOffset.Now).DateTime, (EndDate ?? DateTimeOffset.Now).DateTime.AddDays(1));
        Logs = new ObservableCollection<ActivityLog>(list);
    }
}
