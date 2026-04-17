using GymMembership.ViewModels;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace GymMembership.Views;

public sealed partial class PaymentHistoryPage : Page
{
    public PaymentHistoryViewModel ViewModel { get; } = new();

    public PaymentHistoryPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.LoadCommand.Execute(null);
    }
}
