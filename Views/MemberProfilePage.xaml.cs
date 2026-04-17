using GymMembership.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;

namespace GymMembership.Views;

public sealed partial class MemberProfilePage : Page
{
    public MemberProfileViewModel ViewModel { get; } = new();

    public MemberProfilePage()
    {
        this.InitializeComponent();
        ViewModel.EditRequested += m => Frame.Navigate(typeof(AddMemberPage), m);
        ViewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(ViewModel.QrCodeImage) && ViewModel.QrCodeImage != null)
            {
                LoadQrImage(ViewModel.QrCodeImage);
            }
        };
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is int memberId)
        {
            ViewModel.LoadCommand.Execute(memberId);
        }
    }

    private async void LoadQrImage(byte[] imageBytes)
    {
        var bitmap = new BitmapImage();
        using var stream = new MemoryStream(imageBytes);
        var ras = stream.AsRandomAccessStream();
        await bitmap.SetSourceAsync(ras);
        QrImage.Source = bitmap;
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (Frame.CanGoBack)
            Frame.GoBack();
        else
            Frame.Navigate(typeof(MemberListPage));
    }

    private async void RevokeMembership_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new ContentDialog
        {
            Title = "Revoke Membership",
            Content = "Are you sure you want to revoke this membership? The member will lose access immediately.",
            PrimaryButtonText = "Revoke",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = XamlRoot
        };
        var result = await dlg.ShowAsync();
        if (result == ContentDialogResult.Primary)
            ViewModel.RevokeMembershipCommand.Execute(null);
    }
}
