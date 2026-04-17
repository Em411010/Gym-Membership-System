using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly PaymentService _paymentService = new();
    private readonly MembershipService _membershipService = new();
    private readonly MemberService _memberService = new();
    private readonly AttendanceService _attendanceService = new();
    private readonly PdfReportService _pdfService = new();

    [ObservableProperty] private decimal _totalRevenue;
    [ObservableProperty] private decimal _todayRevenue;
    [ObservableProperty] private int _activeMembersCount;
    [ObservableProperty] private string _periodLabel = string.Empty;
    [ObservableProperty] private string _selectedPreset = "This Month";
    [ObservableProperty] private DateTimeOffset? _filterStart;
    [ObservableProperty] private DateTimeOffset? _filterEnd;
    [ObservableProperty] private bool _isCustom;
    [ObservableProperty] private bool _noPlanData;
    [ObservableProperty] private bool _noTopMembers;
    [ObservableProperty] private bool _noRecentPayments;
    [ObservableProperty] private int _walkInVisitorCount;

    [ObservableProperty] private ObservableCollection<ChartItem> _monthlyRevenueChart = new();
    [ObservableProperty] private ObservableCollection<ChartItem> _planRevenueChart = new();
    [ObservableProperty] private ObservableCollection<ChartItem> _newMembersChart = new();
    [ObservableProperty] private ObservableCollection<TopMemberItem> _topMembers = new();
    [ObservableProperty] private ObservableCollection<PaymentDisplayRow> _recentPayments = new();

    [ObservableProperty] private string _exportStatus = string.Empty;

    [RelayCommand]
    public void Load() => SetPreset("This Month");

    [RelayCommand]
    public void SetPreset(string preset)
    {
        SelectedPreset = preset;
        IsCustom = preset == "Custom";

        if (preset == "Custom") return;

        var today = DateTime.Today;
        switch (preset)
        {
            case "This Week":
                var dow = (int)today.DayOfWeek;
                var monday = today.AddDays(-(dow == 0 ? 6 : dow - 1));
                FilterStart = new DateTimeOffset(monday);
                FilterEnd = new DateTimeOffset(today);
                PeriodLabel = $"{monday:MMM dd} – {today:MMM dd, yyyy}";
                break;
            case "This Month":
                FilterStart = new DateTimeOffset(new DateTime(today.Year, today.Month, 1));
                FilterEnd = new DateTimeOffset(today);
                PeriodLabel = today.ToString("MMMM yyyy");
                break;
            case "This Year":
                FilterStart = new DateTimeOffset(new DateTime(today.Year, 1, 1));
                FilterEnd = new DateTimeOffset(today);
                PeriodLabel = today.Year.ToString();
                break;
        }
        Refresh();
    }

    [RelayCommand]
    public void Refresh()
    {
        var start = (FilterStart ?? DateTimeOffset.Now).DateTime.Date;
        var end = (FilterEnd ?? DateTimeOffset.Now).DateTime.Date.AddDays(1).AddSeconds(-1);

        if (IsCustom)
            PeriodLabel = $"{start:MMM dd} – {end:MMM dd, yyyy}";

        // Summary cards
        var memberRevenue = _paymentService.GetRevenueForPeriod(start, end);
        var visitorRevenue = _attendanceService.GetWalkInRevenueForPeriod(start, end);
        TotalRevenue = memberRevenue + visitorRevenue;
        var todayMemberRev = _paymentService.GetTotalIncomeForToday();
        var todayVisitorRev = _attendanceService.GetWalkInRevenueForPeriod(DateTime.Today, DateTime.Today);
        TodayRevenue = todayMemberRev + todayVisitorRev;
        ActiveMembersCount = _membershipService.GetActiveMembersCount();
        WalkInVisitorCount = _attendanceService.GetWalkInVisitorCountForPeriod(start, end);

        // Charts — always last 6 months, independent of period filter
        LoadMonthlyRevenueChart();
        LoadPlanRevenueChart();
        LoadNewMembersChart();

        // Tables — filtered by selected period
        LoadTopMembers(start, end);
        LoadRecentPayments(start, end);
    }

    private void LoadMonthlyRevenueChart()
    {
        var memberData = _paymentService.GetMonthlyRevenue(6);
        var visitorData = _attendanceService.GetMonthlyWalkInRevenue(6);
        // Combine member + visitor revenue by month
        var combined = memberData.Zip(visitorData, (m, v) => (month: m.month, revenue: m.revenue + v.revenue)).ToList();
        var maxVal = (double)(combined.Max(d => d.revenue));
        if (maxVal <= 0) maxVal = 1;
        MonthlyRevenueChart = new ObservableCollection<ChartItem>(
            combined.Select(d => new ChartItem
            {
                Label = d.month,
                Value = d.revenue,
                BarHeight = d.revenue == 0 ? 0 : Math.Max(4, (double)d.revenue / maxVal * 120),
                FormattedValue = d.revenue >= 1000 ? $"₱{d.revenue / 1000m:F1}k" : $"₱{d.revenue:F0}"
            }));
    }

    private void LoadPlanRevenueChart()
    {
        var data = _paymentService.GetRevenueByPlan();
        NoPlanData = !data.Any();
        if (!data.Any()) { PlanRevenueChart = new(); return; }

        var maxVal = (double)(data.Max(d => d.revenue));
        if (maxVal <= 0) maxVal = 1;
        PlanRevenueChart = new ObservableCollection<ChartItem>(
            data.Select(d => new ChartItem
            {
                Label = d.plan,
                Value = d.revenue,
                BarWidth = d.revenue == 0 ? 0 : Math.Max(4, (double)d.revenue / maxVal * 200),
                FormattedValue = $"₱{d.revenue:N0}"
            }));
    }

    private void LoadNewMembersChart()
    {
        var data = _memberService.GetNewMembersPerMonth(6);
        var maxVal = (double)(data.Max(d => d.count));
        if (maxVal <= 0) maxVal = 1;
        NewMembersChart = new ObservableCollection<ChartItem>(
            data.Select(d => new ChartItem
            {
                Label = d.month,
                Value = d.count,
                BarHeight = d.count == 0 ? 0 : Math.Max(4, d.count / maxVal * 80),
                FormattedValue = d.count.ToString()
            }));
    }

    private void LoadTopMembers(DateTime start, DateTime end)
    {
        var data = _paymentService.GetTopPayingMembers(start, end, 5);
        NoTopMembers = !data.Any();
        TopMembers = new ObservableCollection<TopMemberItem>(data);
    }

    private void LoadRecentPayments(DateTime start, DateTime end)
    {
        // Member payments
        var memberRows = _paymentService.GetPaymentsByDateRange(start, end)
            .Select(p => new PaymentDisplayRow
            {
                PaymentDate = p.PaymentDate,
                MemberName = p.Member?.FullName ?? "Unknown",
                PlanName = p.Membership?.Plan?.PlanName ?? "Walk-in Session",
                AmountPaid = p.AmountPaid,
                PaymentMethod = p.PaymentMethod ?? "Cash",
                Remarks = p.Remarks ?? string.Empty,
                IsWalkIn = p.MembershipId == null
            });

        // Non-member visitor session fees
        var visitorRows = _attendanceService.GetWalkInVisitorsByDateRange(start, end)
            .Where(v => v.FeePaid > 0)
            .Select(v => new PaymentDisplayRow
            {
                PaymentDate = v.TimeIn ?? v.AttendanceDate,
                MemberName = $"{v.VisitorName} (Non-Member)",
                PlanName = "Session",
                AmountPaid = v.FeePaid,
                PaymentMethod = "Cash",
                Remarks = v.Phone ?? string.Empty,
                IsWalkIn = true
            });

        var all = memberRows.Concat(visitorRows)
            .OrderByDescending(r => r.PaymentDate)
            .Take(20)
            .ToList();
        NoRecentPayments = !all.Any();
        RecentPayments = new ObservableCollection<PaymentDisplayRow>(all);
    }

    [RelayCommand]
    private void ExportPdf()
    {
        try
        {
            ExportStatus = "Generating PDF...";
            var path = _pdfService.GenerateAnalyticsReport(
                PeriodLabel,
                TotalRevenue,
                TodayRevenue,
                ActiveMembersCount,
                WalkInVisitorCount,
                MonthlyRevenueChart,
                PlanRevenueChart,
                TopMembers,
                RecentPayments);
            ExportStatus = $"Saved: {path}";
            // Open the PDF
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            ExportStatus = $"Error: {ex.Message}";
        }
    }
}
