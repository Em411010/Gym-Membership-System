using GymMembership.Models;
using GymMembership.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace GymMembership.Views;

public sealed partial class MembershipPlanPage : Page
{
    public MembershipPlanViewModel ViewModel { get; } = new();

    public MembershipPlanPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.LoadPlansCommand.Execute(null);
    }

    private void EditPlan_Click(object sender, RoutedEventArgs e)
    {
        if (sender is HyperlinkButton btn && btn.Tag is MembershipPlan plan)
        {
            ViewModel.SelectPlanCommand.Execute(plan);
            FormTitle.Text = "Edit Plan";
        }
    }
}
