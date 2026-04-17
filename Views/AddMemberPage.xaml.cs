using GymMembership.Models;
using GymMembership.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace GymMembership.Views;

public sealed partial class AddMemberPage : Page
{
    public AddMemberViewModel ViewModel { get; } = new();

    public AddMemberPage()
    {
        this.InitializeComponent();
        ViewModel.MemberSaved += OnMemberSaved;
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.LoadPlansCommand.Execute(null);

        if (e.Parameter is Member member)
        {
            PageTitle.Text = "Edit Member";
            PlanSection.Visibility = Visibility.Collapsed;
            ViewModel.LoadMemberForEdit(member);
        }
    }

    private void OnMemberSaved(Member member)
    {
        if (Frame.CanGoBack)
            Frame.GoBack();
        else
            Frame.Navigate(typeof(MemberListPage));
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (Frame.CanGoBack)
            Frame.GoBack();
        else
            Frame.Navigate(typeof(MemberListPage));
    }
}
