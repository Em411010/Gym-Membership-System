using GymMembership.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Diagnostics;

namespace GymMembership.Services;

public class PdfExportService
{
    private readonly QrCodeService _qrService = new();

    public string ExportMemberQrCard(Member member, Membership? activeMembership = null)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var outputDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "GymQRCodes");
        Directory.CreateDirectory(outputDir);

        var filePath = Path.Combine(outputDir, $"QR_{member.MemberCode}_{member.LastName}.pdf");
        var qrBytes = _qrService.GenerateQrCodeBytes(member.QrCodeValue);

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A6.Landscape());
                page.Margin(16);
                page.DefaultTextStyle(t => t.FontFamily("Segoe UI").FontSize(9));

                page.Content().Column(col =>
                {
                    // Header bar
                    col.Item().Background("#1A1A2E").Padding(10).Row(row =>
                    {
                        row.RelativeItem().Column(inner =>
                        {
                            inner.Item().Text("GYM MEMBERSHIP SYSTEM")
                                .FontColor(Colors.White)
                                .FontSize(11)
                                .Bold()
                                .LetterSpacing(0.08f);
                            inner.Item().Text("Member QR Access Card")
                                .FontColor("#AAAACC")
                                .FontSize(8);
                        });
                        row.ConstantItem(16).Column(inner =>
                        {
                            inner.Item().Width(16).Height(16)
                                .Background("#5B5EA6");
                        });
                    });

                    // Body
                    col.Item().PaddingTop(10).Row(row =>
                    {
                        // Left: QR code
                        row.ConstantItem(130).Column(left =>
                        {
                            left.Item()
                                .Border(1).BorderColor("#E0E0E0")
                                .Padding(6)
                                .Width(118).Height(118)
                                .Image(qrBytes);

                            left.Item().PaddingTop(4).Text("Scan to Check In / Out")
                                .FontSize(7)
                                .FontColor("#888888")
                                .AlignCenter();
                        });

                        // Right: member details
                        row.RelativeItem().PaddingLeft(14).Column(right =>
                        {
                            right.Item().Text(member.FullName)
                                .FontSize(14)
                                .Bold()
                                .FontColor("#1A1A2E");

                            right.Item().PaddingTop(2).Text($"ID: {member.MemberCode}")
                                .FontSize(9)
                                .FontColor("#5B5EA6")
                                .Bold();

                            right.Item().PaddingTop(10).Column(details =>
                            {
                                DetailRow(details, "Gender", member.Gender ?? "—");
                                DetailRow(details, "Contact", member.ContactNumber ?? "—");

                                if (activeMembership != null)
                                {
                                    DetailRow(details, "Plan", activeMembership.Plan?.PlanName ?? "—");
                                    DetailRow(details, "Valid Until",
                                        activeMembership.EndDate.ToString("MMM dd, yyyy"));
                                    DetailRow(details, "Status", activeMembership.Status);
                                }
                                else
                                {
                                    DetailRow(details, "Plan", "No active plan");
                                }
                            });
                        });
                    });
                });

                page.Footer().PaddingTop(6).BorderTop(1).BorderColor("#EEEEEE").PaddingTop(4)
                    .Row(row =>
                    {
                        row.RelativeItem().Text($"Registered: {member.DateRegistered:MMMM dd, yyyy}")
                            .FontSize(7).FontColor("#AAAAAA");
                        row.RelativeItem().Text("Confidential — Do not share")
                            .FontSize(7).FontColor("#AAAAAA").AlignRight();
                    });
            });
        }).GeneratePdf(filePath);

        return filePath;
    }

    public string ExportAllMembersQrCards(IEnumerable<Member> members,
        Func<int, Membership?> getActiveMembership)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var outputDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "GymQRCodes");
        Directory.CreateDirectory(outputDir);

        var filePath = Path.Combine(outputDir,
            $"QR_AllMembers_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

        var memberList = members.ToList();

        Document.Create(container =>
        {
            foreach (var member in memberList)
            {
                var qrBytes = _qrService.GenerateQrCodeBytes(member.QrCodeValue);
                var membership = getActiveMembership(member.MemberId);

                container.Page(page =>
                {
                    page.Size(PageSizes.A6.Landscape());
                    page.Margin(16);
                    page.DefaultTextStyle(t => t.FontFamily("Segoe UI").FontSize(9));

                    page.Content().Column(col =>
                    {
                        col.Item().Background("#1A1A2E").Padding(10).Row(row =>
                        {
                            row.RelativeItem().Column(inner =>
                            {
                                inner.Item().Text("GYM MEMBERSHIP SYSTEM")
                                    .FontColor(Colors.White).FontSize(11).Bold().LetterSpacing(0.08f);
                                inner.Item().Text("Member QR Access Card")
                                    .FontColor("#AAAACC").FontSize(8);
                            });
                            row.ConstantItem(16).Column(inner =>
                                inner.Item().Width(16).Height(16).Background("#5B5EA6"));
                        });

                        col.Item().PaddingTop(10).Row(row =>
                        {
                            row.ConstantItem(130).Column(left =>
                            {
                                left.Item()
                                    .Border(1).BorderColor("#E0E0E0")
                                    .Padding(6)
                                    .Width(118).Height(118)
                                    .Image(qrBytes);
                                left.Item().PaddingTop(4).Text("Scan to Check In / Out")
                                    .FontSize(7).FontColor("#888888").AlignCenter();
                            });

                            row.RelativeItem().PaddingLeft(14).Column(right =>
                            {
                                right.Item().Text(member.FullName).FontSize(14).Bold().FontColor("#1A1A2E");
                                right.Item().PaddingTop(2).Text($"ID: {member.MemberCode}")
                                    .FontSize(9).FontColor("#5B5EA6").Bold();

                                right.Item().PaddingTop(10).Column(details =>
                                {
                                    DetailRow(details, "Gender", member.Gender ?? "—");
                                    DetailRow(details, "Contact", member.ContactNumber ?? "—");
                                    if (membership != null)
                                    {
                                        DetailRow(details, "Plan", membership.Plan?.PlanName ?? "—");
                                        DetailRow(details, "Valid Until", membership.EndDate.ToString("MMM dd, yyyy"));
                                        DetailRow(details, "Status", membership.Status);
                                    }
                                    else
                                        DetailRow(details, "Plan", "No active plan");
                                });
                            });
                        });
                    });

                    page.Footer().PaddingTop(6).BorderTop(1).BorderColor("#EEEEEE").PaddingTop(4)
                        .Row(row =>
                        {
                            row.RelativeItem().Text($"Registered: {member.DateRegistered:MMMM dd, yyyy}")
                                .FontSize(7).FontColor("#AAAAAA");
                            row.RelativeItem().Text("Confidential — Do not share")
                                .FontSize(7).FontColor("#AAAAAA").AlignRight();
                        });
                });
            }
        }).GeneratePdf(filePath);

        return filePath;
    }

    public static void OpenPdf(string filePath)
    {
        Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
    }

    private static void DetailRow(ColumnDescriptor col, string label, string value)
    {
        col.Item().PaddingBottom(3).Row(row =>
        {
            row.ConstantItem(60).Text(label + ":").FontSize(8).FontColor("#666666");
            row.RelativeItem().Text(value).FontSize(8).Bold();
        });
    }
}
