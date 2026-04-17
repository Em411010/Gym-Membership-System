using GymMembership.Models;
using GymMembership.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace GymMembership.Views;

public sealed partial class MemberListPage : Page
{
    public MemberListViewModel ViewModel { get; } = new();

    public MemberListPage()
    {
        this.InitializeComponent();
        ViewModel.AddMemberRequested += () => Frame.Navigate(typeof(AddMemberPage));
        ViewModel.ViewMemberRequested += m => Frame.Navigate(typeof(MemberProfilePage), m.MemberId);
        ViewModel.EditMemberRequested += m => Frame.Navigate(typeof(AddMemberPage), m);
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.LoadMembersCommand.Execute(null);
    }

    private void ViewMember_Click(object sender, RoutedEventArgs e)
    {
        if (sender is HyperlinkButton btn && btn.Tag is Member member)
            Frame.Navigate(typeof(MemberProfilePage), member.MemberId);
    }

    private void EditMember_Click(object sender, RoutedEventArgs e)
    {
        if (sender is HyperlinkButton btn && btn.Tag is Member member)
            Frame.Navigate(typeof(AddMemberPage), member);
    }
}
