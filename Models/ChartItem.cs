namespace GymMembership.Models;

public class ChartItem
{
    public string Label { get; set; } = "";
    public decimal Value { get; set; }
    public double BarHeight { get; set; }   // pixels, 0–120
    public double BarWidth { get; set; }    // pixels, 0–200
    public string FormattedValue { get; set; } = "";
}

public class TopMemberItem
{
    public string MemberName { get; set; } = "";
    public string MemberCode { get; set; } = "";
    public decimal TotalPaid { get; set; }
}
