using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace GymMembership.Helpers;

public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is bool b)
        {
            bool invert = parameter?.ToString() == "Invert";
            return (b ^ invert) ? Visibility.Visible : Visibility.Collapsed;
        }
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        if (value is Visibility v)
            return v == Visibility.Visible;
        return false;
    }
}

public class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        bool invert = parameter?.ToString() == "Invert";
        bool isNull = value == null;
        return (isNull ^ invert) ? Visibility.Collapsed : Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();
}

public class StatusToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        var color = value?.ToString() switch
        {
            "Active"    => Color.FromArgb(255, 76,  175, 80),   // green
            "Expired"   => Color.FromArgb(255, 244, 67,  54),   // red
            "Suspended" => Color.FromArgb(255, 255, 152, 0),    // orange
            "Revoked"   => Color.FromArgb(255, 158, 32,  32),   // dark red
            "Pending"   => Color.FromArgb(255, 33,  150, 243),  // blue
            "TimedIn"   => Color.FromArgb(255, 76,  175, 80),   // green
            "Completed" => Color.FromArgb(255, 33,  150, 243),  // blue
            _           => Color.FromArgb(255, 158, 158, 158)   // gray
        };
        return new SolidColorBrush(color);
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();
}

public class DateFormatConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is DateTime dt)
        {
            string format = parameter?.ToString() ?? "MMM dd, yyyy";
            return dt.ToString(format);
        }
        return "";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();
}

public class DecimalFormatConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is decimal d)
            return d.ToString("N2");
        return "0.00";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        if (value is string s && decimal.TryParse(s, out decimal d))
            return d;
        return 0m;
    }
}
