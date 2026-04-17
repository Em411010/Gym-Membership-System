using GymMembership.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GymMembership.Services;

public class PdfReportService
{
    public string GenerateAnalyticsReport(
        string periodLabel,
        decimal totalRevenue,
        decimal todayRevenue,
        int activeMembers,
        int walkInVisitors,
        IList<ChartItem> monthlyRevenue,
        IList<ChartItem> planRevenue,
        IList<TopMemberItem> topMembers,
        IList<PaymentDisplayRow> recentPayments)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "GymMembership", "Reports");
        Directory.CreateDirectory(folder);

        var fileName = $"Analytics_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        var filePath = Path.Combine(folder, fileName);

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(t => t.FontSize(10).FontFamily("Arial"));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("GYM MEMBERSHIP SYSTEM").FontSize(18).Bold().FontColor("#1E3A5F");
                            c.Item().Text("Analytics Report").FontSize(12).FontColor("#555555");
                        });
                        row.ConstantItem(120).AlignRight().Column(c =>
                        {
                            c.Item().Text($"Period: {periodLabel}").FontSize(9).FontColor("#555555");
                            c.Item().Text($"Generated: {DateTime.Now:MMM dd, yyyy hh:mm tt}").FontSize(9).FontColor("#555555");
                        });
                    });
                    col.Item().PaddingTop(4).BorderBottom(1).BorderColor("#1E3A5F");
                });

                page.Content().PaddingTop(16).Column(col =>
                {
                    // ── Summary Cards ────────────────────────────────
                    col.Item().Text("Summary").FontSize(13).Bold().FontColor("#1E3A5F");
                    col.Item().PaddingTop(6).Row(row =>
                    {
                        SummaryCard(row, "Total Revenue", $"₱{totalRevenue:N2}", "#1565C0");
                        SummaryCard(row, "Today's Revenue", $"₱{todayRevenue:N2}", "#2E7D32");
                        SummaryCard(row, "Active Members", activeMembers.ToString(), "#01579B");
                        SummaryCard(row, "Walk-in Visitors", walkInVisitors.ToString(), "#E65100");
                    });

                    // ── Monthly Revenue ───────────────────────────────
                    col.Item().PaddingTop(16).Text("Monthly Revenue (Last 6 Months)").FontSize(12).Bold().FontColor("#1E3A5F");
                    col.Item().PaddingTop(6).Border(1).BorderColor("#DDDDDD").Table(t =>
                    {
                        t.ColumnsDefinition(c => { foreach (var _ in monthlyRevenue) c.RelativeColumn(); });
                        foreach (var item in monthlyRevenue)
                        {
                            t.Cell().Padding(6).AlignCenter().Column(c =>
                            {
                                c.Item().Text(item.FormattedValue).Bold().FontSize(10).AlignCenter();
                                c.Item().Text(item.Label).FontSize(9).FontColor("#666666").AlignCenter();
                            });
                        }
                    });

                    // ── Revenue by Plan ───────────────────────────────
                    if (planRevenue.Any())
                    {
                        col.Item().PaddingTop(14).Text("Revenue by Membership Plan").FontSize(12).Bold().FontColor("#1E3A5F");
                        col.Item().PaddingTop(6).Border(1).BorderColor("#DDDDDD").Table(t =>
                        {
                            t.ColumnsDefinition(c => { c.RelativeColumn(3); c.RelativeColumn(1); });
                            t.Cell().Padding(6).Background("#1E3A5F").Text("Plan").FontColor("#FFFFFF").Bold().FontSize(9);
                            t.Cell().Padding(6).Background("#1E3A5F").AlignRight().Text("Revenue").FontColor("#FFFFFF").Bold().FontSize(9);
                            bool alt = false;
                            foreach (var item in planRevenue)
                            {
                                var bg = alt ? "#F5F5F5" : "#FFFFFF";
                                t.Cell().Padding(6).Background(bg).Text(item.Label).FontSize(10);
                                t.Cell().Padding(6).Background(bg).AlignRight().Text($"₱{item.Value:N2}").FontSize(10).Bold();
                                alt = !alt;
                            }
                        });
                    }

                    // ── Top Paying Members ────────────────────────────
                    if (topMembers.Any())
                    {
                        col.Item().PaddingTop(14).Text("Top Paying Members").FontSize(12).Bold().FontColor("#1E3A5F");
                        col.Item().PaddingTop(6).Border(1).BorderColor("#DDDDDD").Table(t =>
                        {
                            t.ColumnsDefinition(c => { c.RelativeColumn(2); c.RelativeColumn(1); c.RelativeColumn(1); });
                            t.Cell().Padding(6).Background("#1E3A5F").Text("Member").FontColor("#FFFFFF").Bold().FontSize(9);
                            t.Cell().Padding(6).Background("#1E3A5F").Text("Member Code").FontColor("#FFFFFF").Bold().FontSize(9);
                            t.Cell().Padding(6).Background("#1E3A5F").AlignRight().Text("Total Paid").FontColor("#FFFFFF").Bold().FontSize(9);
                            bool alt = false;
                            foreach (var m in topMembers)
                            {
                                var bg = alt ? "#F5F5F5" : "#FFFFFF";
                                t.Cell().Padding(6).Background(bg).Text(m.MemberName).FontSize(10);
                                t.Cell().Padding(6).Background(bg).Text(m.MemberCode).FontSize(10);
                                t.Cell().Padding(6).Background(bg).AlignRight().Text($"₱{m.TotalPaid:N2}").FontSize(10).Bold();
                                alt = !alt;
                            }
                        });
                    }

                    // ── Recent Payments ───────────────────────────────
                    if (recentPayments.Any())
                    {
                        col.Item().PaddingTop(14).Text("Recent Payments").FontSize(12).Bold().FontColor("#1E3A5F");
                        col.Item().PaddingTop(6).Border(1).BorderColor("#DDDDDD").Table(t =>
                        {
                            t.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(70);  // Date
                                c.RelativeColumn(2);   // Member
                                c.RelativeColumn(2);   // Plan
                                c.ConstantColumn(70);  // Amount
                                c.ConstantColumn(50);  // Method
                            });
                            // Header
                            foreach (var h in new[] { "Date", "Member", "Plan / Type", "Amount", "Method" })
                                t.Cell().Padding(6).Background("#1E3A5F").Text(h).FontColor("#FFFFFF").Bold().FontSize(9);
                            bool alt = false;
                            foreach (var p in recentPayments)
                            {
                                var bg = alt ? "#F5F5F5" : "#FFFFFF";
                                t.Cell().Padding(6).Background(bg).Text(p.PaymentDate.ToString("MM/dd/yy")).FontSize(9);
                                t.Cell().Padding(6).Background(bg).Text(p.MemberName).FontSize(9);
                                t.Cell().Padding(6).Background(bg).Text(p.PlanName).FontSize(9);
                                t.Cell().Padding(6).Background(bg).AlignRight().Text($"₱{p.AmountPaid:N2}").FontSize(9).Bold();
                                t.Cell().Padding(6).Background(bg).Text(p.PaymentMethod).FontSize(9);
                                alt = !alt;
                            }
                        });
                    }
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Page ").FontSize(9).FontColor("#999999");
                    t.CurrentPageNumber().FontSize(9).FontColor("#999999");
                    t.Span(" of ").FontSize(9).FontColor("#999999");
                    t.TotalPages().FontSize(9).FontColor("#999999");
                });
            });
        });

        doc.GeneratePdf(filePath);
        return filePath;
    }

    private static void SummaryCard(RowDescriptor row, string label, string value, string color)
    {
        row.RelativeItem().Border(1).BorderColor(color).Padding(10).Column(c =>
        {
            c.Item().Text(label).FontSize(9).FontColor("#666666");
            c.Item().Text(value).FontSize(14).Bold().FontColor(color);
        });
        row.ConstantItem(6); // spacing
    }
}
