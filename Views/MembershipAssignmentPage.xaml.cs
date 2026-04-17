using GymMembership.Models;
using GymMembership.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace GymMembership.Views;

public sealed partial class MembershipAssignmentPage : Page
{
    public MembershipAssignmentViewModel ViewModel { get; } = new();

    public MembershipAssignmentPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.LoadCommand.Execute(null);
    }

    private void Suspend_Click(object sender, RoutedEventArgs e)
    {
        if (sender is HyperlinkButton btn && btn.Tag is Membership membership)
        {
            if (membership.Status == "Active")
                ViewModel.SuspendCommand.Execute(membership);
            else if (membership.Status == "Suspended")
                ViewModel.ActivateCommand.Execute(membership);
        }
    }
}
