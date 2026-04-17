using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymMembership.Models;
using GymMembership.Services;
using System.Collections.ObjectModel;

namespace GymMembership.ViewModels;

public partial class MemberListViewModel : ObservableObject
{
    private readonly MemberService _memberService = new();
    private readonly MembershipService _membershipService = new();
    private readonly PdfExportService _pdfService = new();

    [ObservableProperty] private ObservableCollection<Member> _members = new();
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private bool _showArchived;
    [ObservableProperty] private Member? _selectedMember;

    public event Action<Member>? ViewMemberRequested;
    public event Action? AddMemberRequested;
    public event Action<Member>? EditMemberRequested;

    [RelayCommand]
    public void LoadMembers()
    {
        var list = ShowArchived
            ? _memberService.GetAllMembers(true)
            : _memberService.GetAllActiveMembers();
        Members = new ObservableCollection<Member>(list);
    }

    [RelayCommand]
    private void Search()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            LoadMembers();
            return;
        }
        var results = _memberService.SearchMembers(SearchText);
        Members = new ObservableCollection<Member>(results);
    }

    [RelayCommand]
    private void AddMember() => AddMemberRequested?.Invoke();

    [RelayCommand]
    private void ViewMember(Member member) => ViewMemberRequested?.Invoke(member);

    [RelayCommand]
    private void EditMember(Member member) => EditMemberRequested?.Invoke(member);

    [RelayCommand]
    private void ArchiveMember(Member member)
    {
        _memberService.ArchiveMember(member.MemberId);
        LoadMembers();
    }

    [RelayCommand]
    private void ReactivateMember(Member member)
    {
        _memberService.ReactivateMember(member.MemberId);
        LoadMembers();
    }

    partial void OnSearchTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            LoadMembers();
    }

    partial void OnShowArchivedChanged(bool value) => LoadMembers();

    [RelayCommand]
    private void ExportAllQrPdf()
    {
        var activeMembers = _memberService.GetAllActiveMembers();
        var path = _pdfService.ExportAllMembersQrCards(
            activeMembers,
            id => _membershipService.GetActiveMembership(id));
        PdfExportService.OpenPdf(path);
    }
}
