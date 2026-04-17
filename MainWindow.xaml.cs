using Microsoft.UI.Xaml;

namespace GymMembership;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        this.InitializeComponent();
        App.MainWindow = this;
        Title = "Gym Membership and QR-Based Attendance Management System";
        this.ExtendsContentIntoTitleBar = false;
    }

    private void LoginPage_LoginSucceeded(object sender, EventArgs e)
    {
        LoginPage.Visibility = Visibility.Collapsed;
        ShellPage.Visibility = Visibility.Visible;
        ShellPage.Initialize();
    }

    private void ShellPage_LogoutRequested(object sender, EventArgs e)
    {
        ShellPage.Visibility = Visibility.Collapsed;
        LoginPage.Visibility = Visibility.Visible;
        LoginPage.Reset();
    }
}
