using GymMembership.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace GymMembership.Views;

public sealed partial class ShellPage : UserControl
{
    public event EventHandler? LogoutRequested;

    public ShellPage()
    {
        this.InitializeComponent();
    }

    public void Initialize()
    {
        var user = AuthService.CurrentUser;
        if (user != null)
        {
            UserNameText.Text = user.FullName;
            UserRoleText.Text = user.Role == "Admin" ? "System Administrator" : "Staff Member";

            // Hide admin-only items for staff
            StaffNavItem.Visibility = AuthService.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            AuditLogNavItem.Visibility = AuthService.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        // Navigate to dashboard
        NavView.SelectedItem = NavView.MenuItems[0];
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem item)
        {
            var tag = item.Tag?.ToString();
            switch (tag)
            {
                case "Dashboard":
                    ContentFrame.Navigate(typeof(DashboardPage));
                    break;
                case "Members":
                    ContentFrame.Navigate(typeof(MemberListPage));
                    break;
                case "Plans":
                    ContentFrame.Navigate(typeof(MembershipPlanPage));
                    break;
                case "Renewals":
                    ContentFrame.Navigate(typeof(MembershipAssignmentPage));
                    break;
                case "PaymentHistory":
                    ContentFrame.Navigate(typeof(PaymentHistoryPage));
                    break;
                case "QrAttendance":
                    ContentFrame.Navigate(typeof(QrAttendancePage));
                    break;
                case "WalkIn":
                    ContentFrame.Navigate(typeof(WalkInPage));
                    break;
                case "AttendanceLogs":
                    ContentFrame.Navigate(typeof(AttendanceLogsPage));
                    break;
                case "Reports":
                    ContentFrame.Navigate(typeof(ReportsPage));
                    break;
                case "Staff":
                    ContentFrame.Navigate(typeof(StaffManagementPage));
                    break;
                case "AuditLog":
                    ContentFrame.Navigate(typeof(AuditLogPage));
                    break;
                case "Settings":
                    ContentFrame.Navigate(typeof(SettingsPage));
                    break;
                case "Logout":
                    new AuthService().Logout();
                    LogoutRequested?.Invoke(this, EventArgs.Empty);
                    break;
            }
        }
    }

    public void NavigateTo(string tag, object? parameter = null)
    {
        switch (tag)
        {
            case "AddMember":
                ContentFrame.Navigate(typeof(AddMemberPage));
                break;
            case "EditMember":
                ContentFrame.Navigate(typeof(AddMemberPage), parameter);
                break;
            case "MemberProfile":
                ContentFrame.Navigate(typeof(MemberProfilePage), parameter);
                break;
        }
    }
}
