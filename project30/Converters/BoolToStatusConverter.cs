using System.Globalization;

namespace project30.Converters;

public class BoolToStatusConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool flag = value is bool b && b;
        if (parameter is string param && param.Contains('|'))
        {
            var parts = param.Split('|');
            return flag ? parts[0] : parts[1];
        }
        return flag ? "בוצע" : "ממתין";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}