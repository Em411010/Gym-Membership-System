using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class PaymentHistoryViewModel : ObservableObject
{
    private readonly PaymentService _paymentService = new();

    [ObservableProperty] private ObservableCollection<Payment> _payments = new();
    [ObservableProperty] private DateTimeOffset? _startDate = DateTimeOffset.Now.AddMonths(-1);
    [ObservableProperty] private DateTimeOffset? _endDate = DateTimeOffset.Now;
    [ObservableProperty] private decimal _totalAmount;

    [RelayCommand]
    public void Load()
    {
        var list = _paymentService.GetPaymentsByDateRange((StartDate ?? DateTimeOffset.Now).DateTime, (EndDate ?? DateTimeOffset.Now).DateTime);
        Payments = new ObservableCollection<Payment>(list);
        TotalAmount = list.Sum(p => p.AmountPaid);
    }

    [RelayCommand]
    private void Filter()
    {
        Load();
    }
}
